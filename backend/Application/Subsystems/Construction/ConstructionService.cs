using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Domain.Interfaces;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.Construction;

public class ConstructionService : IConstructionService
{
    private readonly QldaDbContext _db;
    private readonly IUnitOfWork _unitOfWork;

    public ConstructionService(QldaDbContext db, IUnitOfWork unitOfWork)
    {
        _db = db;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<WorkItemDto>> GetWorkItemsByContractAsync(
        string maHopDong,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var hopDong = await _db.HopDongs
            .AsNoTracking()
            .Include(hd => hd.DuAn)
                .ThenInclude(da => da.PhanBos)
            .FirstOrDefaultAsync(hd => hd.MaHopDong == maHopDong, cancellationToken)
            ?? throw new DomainValidationException("Contract not found.", 404);

        EnsureProjectInScope(hopDong.DuAn, currentUser);

        var items = await _db.HangMucs
            .AsNoTracking()
            .Where(hm => hm.MaHopDong == maHopDong)
            .Include(hm => hm.NghiemThus)
            .Include(hm => hm.NhatKys)
            .OrderBy(hm => hm.MaHangMuc)
            .ToListAsync(cancellationToken);

        return items.Select(ToWorkItemDto).ToList();
    }

    public async Task<WorkItemDto> CreateWorkItemAsync(
        string maHopDong,
        WorkItemRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenHangMuc.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Work item name is required.", 400);

        if (request.KhoiLuongDuToan <= 0)
            throw new DomainValidationException("Estimated quantity must be greater than 0.", 400);

        if (request.DonGiaDuToan < 0)
            throw new DomainValidationException("Estimated unit price must be >= 0.", 400);

        var hopDong = await _db.HopDongs
            .Include(hd => hd.DuAn)
                .ThenInclude(da => da.PhanBos)
            .Include(hd => hd.HangMucs)
            .FirstOrDefaultAsync(hd => hd.MaHopDong == maHopDong, cancellationToken)
            ?? throw new DomainValidationException("Contract not found.", 404);

        EnsureAssignedToProject(hopDong.DuAn, currentUser);

        if (!hopDong.DuAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Work items can only be created when project is PheDuyet or DangThucHien (current: {hopDong.DuAn.TrangThai}).",
                400);

        var newAmount = Math.Round(request.KhoiLuongDuToan * request.DonGiaDuToan, 2, MidpointRounding.AwayFromZero);
        var currentTotal = hopDong.HangMucs.Sum(hm => hm.TinhThanhTien());
        if (currentTotal + newAmount > hopDong.GiaTriHopDong)
            throw new DomainValidationException(
                "Total work item estimated amount exceeds contract value (BR-04).",
                400);

        var lastCode = await _db.HangMucs
            .OrderByDescending(hm => hm.MaHangMuc.Length)
            .ThenByDescending(hm => hm.MaHangMuc)
            .Select(hm => hm.MaHangMuc)
            .FirstOrDefaultAsync(cancellationToken);

        var entity = new HangMuc
        {
            MaHangMuc = CodeGenerator.NextCode("HM", lastCode),
            MaHopDong = hopDong.MaHopDong,
            TenHangMuc = ten,
            KhoiLuongDuToan = request.KhoiLuongDuToan,
            DonGiaDuToan = request.DonGiaDuToan,
            TrangThai = TrangThaiHangMuc.ChuaThiCong
        };

        _db.HangMucs.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return ToWorkItemDto(entity);
    }

    public async Task<WorkItemDto> UpdateWorkItemAsync(
        string maHopDong,
        string maHangMuc,
        WorkItemRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenHangMuc.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Work item name is required.", 400);

        if (request.KhoiLuongDuToan <= 0)
            throw new DomainValidationException("Estimated quantity must be greater than 0.", 400);

        if (request.DonGiaDuToan < 0)
            throw new DomainValidationException("Estimated unit price must be >= 0.", 400);

        var hopDong = await _db.HopDongs
            .Include(hd => hd.DuAn)
                .ThenInclude(da => da.PhanBos)
            .Include(hd => hd.HangMucs)
                .ThenInclude(hm => hm.NghiemThus)
            .Include(hd => hd.HangMucs)
                .ThenInclude(hm => hm.NhatKys)
            .FirstOrDefaultAsync(hd => hd.MaHopDong == maHopDong, cancellationToken)
            ?? throw new DomainValidationException("Contract not found.", 404);

        EnsureAssignedToProject(hopDong.DuAn, currentUser);

        if (!hopDong.DuAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Work items cannot be edited when project is in status {hopDong.DuAn.TrangThai}.",
                400);

        var entity = hopDong.HangMucs.FirstOrDefault(hm => hm.MaHangMuc == maHangMuc)
            ?? throw new DomainValidationException("Work item not found.", 404);

        var acceptedQty = entity.NghiemThus
            .Where(nt => nt.KetQua == KetQuaNghiemThu.Dat)
            .Sum(nt => nt.KhoiLuongNT);

        if (request.KhoiLuongDuToan < acceptedQty)
            throw new DomainValidationException(
                "Estimated quantity cannot be less than total passed acceptance quantity (BR-06).",
                400);

        var newAmount = Math.Round(request.KhoiLuongDuToan * request.DonGiaDuToan, 2, MidpointRounding.AwayFromZero);
        var otherTotal = hopDong.HangMucs
            .Where(hm => hm.MaHangMuc != maHangMuc)
            .Sum(hm => hm.TinhThanhTien());

        if (otherTotal + newAmount > hopDong.GiaTriHopDong)
            throw new DomainValidationException(
                "Total work item estimated amount exceeds contract value (BR-04).",
                400);

        entity.TenHangMuc = ten;
        entity.KhoiLuongDuToan = request.KhoiLuongDuToan;
        entity.DonGiaDuToan = request.DonGiaDuToan;

        if (acceptedQty == entity.KhoiLuongDuToan)
            entity.TrangThai = TrangThaiHangMuc.HoanThanh;
        else if (entity.TrangThai == TrangThaiHangMuc.HoanThanh && acceptedQty < entity.KhoiLuongDuToan)
            entity.TrangThai = TrangThaiHangMuc.DangThiCong;

        await _db.SaveChangesAsync(cancellationToken);

        return ToWorkItemDto(entity);
    }

    public async Task DeleteWorkItemAsync(
        string maHopDong,
        string maHangMuc,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.HangMucs
            .Include(hm => hm.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .FirstOrDefaultAsync(hm => hm.MaHopDong == maHopDong && hm.MaHangMuc == maHangMuc, cancellationToken)
            ?? throw new DomainValidationException("Work item not found.", 404);

        EnsureAssignedToProject(entity.HopDong.DuAn, currentUser);

        var hasLogs = await _db.NhatKys.AnyAsync(nk => nk.MaHangMuc == maHangMuc, cancellationToken);
        if (hasLogs)
            throw new DomainValidationException("Cannot delete work item that already has daily logs.", 409);

        var hasAcceptances = await _db.NghiemThus.AnyAsync(nt => nt.MaHangMuc == maHangMuc, cancellationToken);
        if (hasAcceptances)
            throw new DomainValidationException("Cannot delete work item that already has acceptance records.", 409);

        _db.HangMucs.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<WorkItemDto> UpdateWorkItemStatusAsync(
        string maHangMuc,
        TrangThaiHangMuc targetStatus,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.HangMucs
            .Include(hm => hm.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .Include(hm => hm.NghiemThus)
            .Include(hm => hm.NhatKys)
            .FirstOrDefaultAsync(hm => hm.MaHangMuc == maHangMuc, cancellationToken)
            ?? throw new DomainValidationException("Work item not found.", 404);

        EnsureAssignedToProject(entity.HopDong.DuAn, currentUser);

        if (!entity.HopDong.DuAn.ChoPhepThiCongVaNghiemThu())
            throw new DomainValidationException(
                $"Work item status can only be updated when project is DangThucHien (current: {entity.HopDong.DuAn.TrangThai}).",
                400);

        if (targetStatus == TrangThaiHangMuc.HoanThanh)
            throw new DomainValidationException(
                "Work item cannot be manually set to HoanThanh; it is completed automatically upon 100% passed acceptance (BR-06).",
                400);

        if (entity.TrangThai == TrangThaiHangMuc.HoanThanh)
            throw new DomainValidationException("Cannot manually change status of a completed work item.", 400);

        var validTransition = (entity.TrangThai, targetStatus) switch
        {
            (TrangThaiHangMuc.ChuaThiCong, TrangThaiHangMuc.DangThiCong) => true,
            (TrangThaiHangMuc.DangThiCong, TrangThaiHangMuc.TamDung) => true,
            (TrangThaiHangMuc.TamDung, TrangThaiHangMuc.DangThiCong) => true,
            _ => false
        };

        if (!validTransition)
            throw new DomainValidationException(
                $"Transition from {entity.TrangThai} to {targetStatus} is not allowed (BR-06).",
                400);

        entity.TrangThai = targetStatus;
        await _db.SaveChangesAsync(cancellationToken);

        return ToWorkItemDto(entity);
    }

    public async Task<IReadOnlyList<DailyLogDto>> GetDailyLogsAsync(
        string maHangMuc,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var hangMuc = await _db.HangMucs
            .AsNoTracking()
            .Include(hm => hm.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .FirstOrDefaultAsync(hm => hm.MaHangMuc == maHangMuc, cancellationToken)
            ?? throw new DomainValidationException("Work item not found.", 404);

        EnsureProjectInScope(hangMuc.HopDong.DuAn, currentUser);

        return await _db.NhatKys
            .AsNoTracking()
            .Where(nk => nk.MaHangMuc == maHangMuc)
            .OrderByDescending(nk => nk.NgayGhi)
            .ThenByDescending(nk => nk.MaNhatKy)
            .Select(nk => new DailyLogDto(nk.MaNhatKy, nk.MaHangMuc, nk.NgayGhi, nk.NoiDung))
            .ToListAsync(cancellationToken);
    }

    public async Task<DailyLogDto> CreateDailyLogAsync(
        string maHangMuc,
        CreateDailyLogRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var noiDung = request.NoiDung.Trim();
        if (string.IsNullOrWhiteSpace(noiDung))
            throw new DomainValidationException("Daily log content is required.", 400);

        var hangMuc = await _db.HangMucs
            .Include(hm => hm.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .FirstOrDefaultAsync(hm => hm.MaHangMuc == maHangMuc, cancellationToken)
            ?? throw new DomainValidationException("Work item not found.", 404);

        EnsureAssignedToProject(hangMuc.HopDong.DuAn, currentUser);

        if (!hangMuc.HopDong.DuAn.ChoPhepThiCongVaNghiemThu())
            throw new DomainValidationException(
                $"Daily logs can only be recorded when project is DangThucHien (current: {hangMuc.HopDong.DuAn.TrangThai}).",
                400);

        if (!hangMuc.HopDong.ConHieuLucTai(request.NgayGhi))
            throw new DomainValidationException(
                "Log date must fall within the contract effective period (BR-09).",
                400);

        var lastCode = await _db.NhatKys
            .OrderByDescending(nk => nk.MaNhatKy.Length)
            .ThenByDescending(nk => nk.MaNhatKy)
            .Select(nk => nk.MaNhatKy)
            .FirstOrDefaultAsync(cancellationToken);

        var log = new NhatKy
        {
            MaNhatKy = CodeGenerator.NextCode("NK", lastCode),
            MaHangMuc = hangMuc.MaHangMuc,
            NgayGhi = request.NgayGhi,
            NoiDung = noiDung
        };

        _db.NhatKys.Add(log);
        await _db.SaveChangesAsync(cancellationToken);

        return new DailyLogDto(log.MaNhatKy, log.MaHangMuc, log.NgayGhi, log.NoiDung);
    }

    public async Task<IReadOnlyList<AcceptanceDto>> GetAcceptancesAsync(
        string maHangMuc,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var hangMuc = await _db.HangMucs
            .AsNoTracking()
            .Include(hm => hm.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .FirstOrDefaultAsync(hm => hm.MaHangMuc == maHangMuc, cancellationToken)
            ?? throw new DomainValidationException("Work item not found.", 404);

        EnsureProjectInScope(hangMuc.HopDong.DuAn, currentUser);

        var records = await _db.NghiemThus
            .AsNoTracking()
            .Where(nt => nt.MaHangMuc == maHangMuc)
            .Include(nt => nt.CanCuGiaiNgans)
                .ThenInclude(cc => cc.GiaiNgan)
            .OrderByDescending(nt => nt.NgayNghiemThu)
            .ThenByDescending(nt => nt.MaNghiemThu)
            .ToListAsync(cancellationToken);

        return records.Select(nt => ToAcceptanceDto(nt, hangMuc.DonGiaDuToan)).ToList();
    }

    public async Task<AcceptanceDto> CreateAcceptanceAsync(
        string maHangMuc,
        AcceptanceRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        if (request.KhoiLuongNT <= 0)
            throw new DomainValidationException("Acceptance quantity must be greater than 0.", 400);
        if (request.HaoHut < 0)
            throw new DomainValidationException("Loss quantity must be >= 0.", 400);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var hangMuc = await _db.HangMucs
                .Include(hm => hm.HopDong)
                    .ThenInclude(hd => hd.DuAn)
                        .ThenInclude(da => da.PhanBos)
                .Include(hm => hm.NghiemThus)
                .FirstOrDefaultAsync(hm => hm.MaHangMuc == maHangMuc, cancellationToken)
                ?? throw new DomainValidationException("Work item not found.", 404);

            EnsureAssignedToProject(hangMuc.HopDong.DuAn, currentUser);

            if (!hangMuc.HopDong.DuAn.ChoPhepThiCongVaNghiemThu())
                throw new DomainValidationException(
                    $"Acceptance can only be recorded when project is DangThucHien (current: {hangMuc.HopDong.DuAn.TrangThai}).",
                    400);

            if (!hangMuc.HopDong.ConHieuLucTai(request.NgayNghiemThu))
                throw new DomainValidationException(
                    "Acceptance date must fall within the contract effective period (BR-09).",
                    400);

            var currentPassedQty = hangMuc.NghiemThus
                .Where(nt => nt.KetQua == KetQuaNghiemThu.Dat)
                .Sum(nt => nt.KhoiLuongNT);

            if (request.KetQua == KetQuaNghiemThu.Dat && currentPassedQty + request.KhoiLuongNT > hangMuc.KhoiLuongDuToan)
                throw new DomainValidationException(
                    "Cumulative passed acceptance quantity exceeds estimated work item quantity (BR-06).",
                    400);

            var year = DateTime.UtcNow.Year;
            var prefix = $"NTH-{year}-";
            var lastCode = await _db.NghiemThus
                .Where(nt => nt.MaNghiemThu.StartsWith(prefix))
                .OrderByDescending(nt => nt.MaNghiemThu.Length)
                .ThenByDescending(nt => nt.MaNghiemThu)
                .Select(nt => nt.MaNghiemThu)
                .FirstOrDefaultAsync(cancellationToken);

            var record = new NghiemThu
            {
                MaNghiemThu = CodeGenerator.NextYearlyCode("NTH", year, lastCode),
                MaHangMuc = hangMuc.MaHangMuc,
                NgayNghiemThu = request.NgayNghiemThu,
                KetQua = request.KetQua,
                KhoiLuongNT = request.KhoiLuongNT,
                HaoHut = request.HaoHut
            };

            _db.NghiemThus.Add(record);

            if (request.KetQua == KetQuaNghiemThu.Dat && currentPassedQty + request.KhoiLuongNT == hangMuc.KhoiLuongDuToan)
                hangMuc.TrangThai = TrangThaiHangMuc.HoanThanh;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return ToAcceptanceDto(record, hangMuc.DonGiaDuToan);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<AcceptanceDto> UpdateAcceptanceAsync(
        string id,
        AcceptanceRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        if (request.KhoiLuongNT <= 0)
            throw new DomainValidationException("Acceptance quantity must be greater than 0.", 400);
        if (request.HaoHut < 0)
            throw new DomainValidationException("Loss quantity must be >= 0.", 400);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var record = await _db.NghiemThus
                .Include(nt => nt.CanCuGiaiNgans)
                    .ThenInclude(cc => cc.GiaiNgan)
                .Include(nt => nt.HangMuc)
                    .ThenInclude(hm => hm.HopDong)
                        .ThenInclude(hd => hd.DuAn)
                            .ThenInclude(da => da.PhanBos)
                .Include(nt => nt.HangMuc)
                    .ThenInclude(hm => hm.NghiemThus)
                .FirstOrDefaultAsync(nt => nt.MaNghiemThu == id, cancellationToken)
                ?? throw new DomainValidationException("Acceptance record not found.", 404);

            EnsureAssignedToProject(record.HangMuc.HopDong.DuAn, currentUser);

            if (!record.HangMuc.HopDong.DuAn.ChoPhepThiCongVaNghiemThu())
                throw new DomainValidationException(
                    $"Acceptance cannot be updated when project is in status {record.HangMuc.HopDong.DuAn.TrangThai}.",
                    400);

            var hasActiveDisbursementRef = record.CanCuGiaiNgans
                .Any(cc => cc.GiaiNgan.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi);
            if (hasActiveDisbursementRef)
                throw new DomainValidationException(
                    "Cannot modify acceptance record already referenced by a non-failed disbursement (BR-08).",
                    409);

            if (!record.HangMuc.HopDong.ConHieuLucTai(request.NgayNghiemThu))
                throw new DomainValidationException(
                    "Acceptance date must fall within the contract effective period (BR-09).",
                    400);

            var otherPassedQty = record.HangMuc.NghiemThus
                .Where(nt => nt.MaNghiemThu != id && nt.KetQua == KetQuaNghiemThu.Dat)
                .Sum(nt => nt.KhoiLuongNT);

            var newTotalPassed = otherPassedQty + (request.KetQua == KetQuaNghiemThu.Dat ? request.KhoiLuongNT : 0m);
            if (newTotalPassed > record.HangMuc.KhoiLuongDuToan)
                throw new DomainValidationException(
                    "Cumulative passed acceptance quantity exceeds estimated work item quantity (BR-06).",
                    400);

            record.NgayNghiemThu = request.NgayNghiemThu;
            record.KetQua = request.KetQua;
            record.KhoiLuongNT = request.KhoiLuongNT;
            record.HaoHut = request.HaoHut;

            if (newTotalPassed == record.HangMuc.KhoiLuongDuToan)
                record.HangMuc.TrangThai = TrangThaiHangMuc.HoanThanh;
            else if (record.HangMuc.TrangThai == TrangThaiHangMuc.HoanThanh)
                record.HangMuc.TrangThai = TrangThaiHangMuc.DangThiCong;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return ToAcceptanceDto(record, record.HangMuc.DonGiaDuToan);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteAcceptanceAsync(
        string id,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var record = await _db.NghiemThus
                .Include(nt => nt.CanCuGiaiNgans)
                    .ThenInclude(cc => cc.GiaiNgan)
                .Include(nt => nt.HangMuc)
                    .ThenInclude(hm => hm.HopDong)
                        .ThenInclude(hd => hd.DuAn)
                            .ThenInclude(da => da.PhanBos)
                .Include(nt => nt.HangMuc)
                    .ThenInclude(hm => hm.NghiemThus)
                .FirstOrDefaultAsync(nt => nt.MaNghiemThu == id, cancellationToken)
                ?? throw new DomainValidationException("Acceptance record not found.", 404);

            EnsureAssignedToProject(record.HangMuc.HopDong.DuAn, currentUser);

            if (!record.HangMuc.HopDong.DuAn.ChoPhepThiCongVaNghiemThu())
                throw new DomainValidationException(
                    $"Acceptance cannot be deleted when project is in status {record.HangMuc.HopDong.DuAn.TrangThai}.",
                    400);

            var hasActiveDisbursementRef = record.CanCuGiaiNgans
                .Any(cc => cc.GiaiNgan.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi);
            if (hasActiveDisbursementRef)
                throw new DomainValidationException(
                    "Cannot delete acceptance record already referenced by a non-failed disbursement (BR-08).",
                    409);

            var remainingPassedQty = record.HangMuc.NghiemThus
                .Where(nt => nt.MaNghiemThu != id && nt.KetQua == KetQuaNghiemThu.Dat)
                .Sum(nt => nt.KhoiLuongNT);

            _db.NghiemThus.Remove(record);

            if (record.HangMuc.TrangThai == TrangThaiHangMuc.HoanThanh && remainingPassedQty < record.HangMuc.KhoiLuongDuToan)
                record.HangMuc.TrangThai = TrangThaiHangMuc.DangThiCong;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static void EnsureProjectInScope(DuAn duAn, CurrentUserInfo user)
    {
        var allowed = user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => true,
            VaiTroHeThong.TruongPhong => duAn.MaPhong == user.MaPhongBan,
            VaiTroHeThong.CanBoDuAn or VaiTroHeThong.ThanhVien =>
                duAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien),
            _ => false
        };

        if (!allowed)
            throw new DomainValidationException("Access denied for this project.", 403);
    }

    private static void EnsureAssignedToProject(DuAn duAn, CurrentUserInfo user)
    {
        var assigned = duAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien);
        if (!assigned)
            throw new DomainValidationException("Access denied: you are not assigned to this project (BR-13).", 403);
    }

    private static WorkItemDto ToWorkItemDto(HangMuc hm)
    {
        var passedQty = hm.NghiemThus
            .Where(nt => nt.KetQua == KetQuaNghiemThu.Dat)
            .Sum(nt => nt.KhoiLuongNT);
        var pct = hm.KhoiLuongDuToan > 0
            ? Math.Round(passedQty / hm.KhoiLuongDuToan * 100m, 2, MidpointRounding.AwayFromZero)
            : 0m;

        return new WorkItemDto(
            hm.MaHangMuc,
            hm.MaHopDong,
            hm.TenHangMuc,
            hm.KhoiLuongDuToan,
            hm.DonGiaDuToan,
            hm.TinhThanhTien(),
            hm.TrangThai,
            passedQty,
            pct,
            hm.NhatKys.Count,
            hm.NghiemThus.Count);
    }

    private static AcceptanceDto ToAcceptanceDto(NghiemThu nt, decimal donGiaDuToan)
    {
        var eligible = nt.KetQua == KetQuaNghiemThu.Dat
            ? Math.Round(nt.KhoiLuongNT * donGiaDuToan, 2, MidpointRounding.AwayFromZero)
            : 0m;
        var hasRef = nt.CanCuGiaiNgans.Any(cc => cc.GiaiNgan?.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi);

        return new AcceptanceDto(
            nt.MaNghiemThu,
            nt.MaHangMuc,
            nt.NgayNghiemThu,
            nt.KetQua,
            nt.KhoiLuongNT,
            nt.HaoHut,
            eligible,
            hasRef);
    }
}
