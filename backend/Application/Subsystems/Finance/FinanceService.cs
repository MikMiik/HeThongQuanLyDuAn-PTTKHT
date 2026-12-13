using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Domain.Interfaces;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.Finance;

public class FinanceService : IFinanceService
{
    private readonly QldaDbContext _db;
    private readonly IUnitOfWork _unitOfWork;

    public FinanceService(QldaDbContext db, IUnitOfWork unitOfWork)
    {
        _db = db;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CapitalPlanDto>> GetCapitalPlansAsync(
        CurrentUserInfo currentUser,
        string? maDuAn,
        int? nam,
        TrangThaiKHV? trangThai,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyPlanScope(_db.KeHoachVons.AsNoTracking(), currentUser)
            .Include(kh => kh.DuAn)
            .Include(kh => kh.GiaiNgans)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(maDuAn))
            query = query.Where(kh => kh.MaDuAn == maDuAn);

        if (nam.HasValue)
            query = query.Where(kh => kh.Nam == nam.Value);

        if (trangThai.HasValue)
            query = query.Where(kh => kh.TrangThai == trangThai.Value);

        var items = await query
            .OrderByDescending(kh => kh.Nam)
            .ThenBy(kh => kh.MaKeHoachVon)
            .ToListAsync(cancellationToken);

        return items.Select(ToCapitalPlanDto).ToList();
    }

    public async Task<CapitalPlanDto> CreateCapitalPlanAsync(
        CreateCapitalPlanRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        if (request.SoVonPhanBo <= 0)
            throw new DomainValidationException("Allocated capital must be greater than 0.", 400);

        var duAn = await _db.DuAns
            .FirstOrDefaultAsync(da => da.MaDuAn == request.MaDuAn, cancellationToken)
            ?? throw new DomainValidationException("Project not found.", 404);

        if (duAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!duAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Capital plans can only be created when project is PheDuyet or DangThucHien (current: {duAn.TrangThai}).",
                400);

        var yearExists = await _db.KeHoachVons
            .AnyAsync(kh => kh.MaDuAn == request.MaDuAn && kh.Nam == request.Nam, cancellationToken);
        if (yearExists)
            throw new DomainValidationException($"Capital plan for year {request.Nam} already exists for this project.", 409);

        var existingTotal = await _db.KeHoachVons
            .Where(kh => kh.MaDuAn == request.MaDuAn && kh.TrangThai != TrangThaiKHV.TuChoi)
            .SumAsync(kh => (decimal?)kh.SoVonPhanBo, cancellationToken) ?? 0m;

        if (existingTotal + request.SoVonPhanBo > duAn.TongVonDuToan)
            throw new DomainValidationException(
                "Total annual capital plans exceed project total estimated capital (BR-03).",
                400);

        var prefix = $"KHV-{request.Nam}-";
        var lastCode = await _db.KeHoachVons
            .Where(kh => kh.MaKeHoachVon.StartsWith(prefix))
            .OrderByDescending(kh => kh.MaKeHoachVon.Length)
            .ThenByDescending(kh => kh.MaKeHoachVon)
            .Select(kh => kh.MaKeHoachVon)
            .FirstOrDefaultAsync(cancellationToken);

        var plan = new KeHoachVon
        {
            MaKeHoachVon = CodeGenerator.NextYearlyCode("KHV", request.Nam, lastCode),
            MaDuAn = duAn.MaDuAn,
            Nam = request.Nam,
            SoVonPhanBo = request.SoVonPhanBo,
            TrangThai = TrangThaiKHV.Nhap,
            DuAn = duAn
        };

        _db.KeHoachVons.Add(plan);
        await _db.SaveChangesAsync(cancellationToken);

        return ToCapitalPlanDto(plan);
    }

    public async Task<CapitalPlanDto> UpdateCapitalPlanAsync(
        string id,
        UpdateCapitalPlanRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        if (request.SoVonPhanBo <= 0)
            throw new DomainValidationException("Allocated capital must be greater than 0.", 400);

        var plan = await _db.KeHoachVons
            .Include(kh => kh.DuAn)
            .Include(kh => kh.GiaiNgans)
            .FirstOrDefaultAsync(kh => kh.MaKeHoachVon == id, cancellationToken)
            ?? throw new DomainValidationException("Capital plan not found.", 404);

        if (plan.DuAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!plan.DuAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Capital plan cannot be modified when project is in status {plan.DuAn.TrangThai}.",
                400);

        if (plan.TrangThai == TrangThaiKHV.TuChoi)
            throw new DomainValidationException("Rejected capital plan must be reopened to Nhap before editing.", 400);

        var disbursed = plan.GiaiNgans
            .Where(gn => gn.CoTinhVaoHanMuc())
            .Sum(gn => gn.SoTienGiaiNgan);

        if (request.SoVonPhanBo < disbursed)
            throw new DomainValidationException(
                "Allocated capital cannot be less than total non-failed disbursements (BR-03).",
                400);

        var otherActiveTotal = await _db.KeHoachVons
            .Where(kh => kh.MaDuAn == plan.MaDuAn && kh.MaKeHoachVon != id && kh.TrangThai != TrangThaiKHV.TuChoi)
            .SumAsync(kh => (decimal?)kh.SoVonPhanBo, cancellationToken) ?? 0m;

        if (otherActiveTotal + request.SoVonPhanBo > plan.DuAn.TongVonDuToan)
            throw new DomainValidationException(
                "Total annual capital plans exceed project total estimated capital (BR-03).",
                400);

        plan.SoVonPhanBo = request.SoVonPhanBo;
        if (plan.TrangThai == TrangThaiKHV.DaDuyet)
            plan.TrangThai = TrangThaiKHV.ChoDuyet;

        await _db.SaveChangesAsync(cancellationToken);

        return ToCapitalPlanDto(plan);
    }

    public async Task<CapitalPlanDto> UpdateCapitalPlanStatusAsync(
        string id,
        TrangThaiKHV targetStatus,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var plan = await _db.KeHoachVons
            .Include(kh => kh.DuAn)
            .Include(kh => kh.GiaiNgans)
            .FirstOrDefaultAsync(kh => kh.MaKeHoachVon == id, cancellationToken)
            ?? throw new DomainValidationException("Capital plan not found.", 404);

        if (currentUser.VaiTro == VaiTroHeThong.TruongPhong && plan.DuAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        var allowed = (plan.TrangThai, targetStatus, currentUser.VaiTro) switch
        {
            (TrangThaiKHV.Nhap, TrangThaiKHV.ChoDuyet, VaiTroHeThong.TruongPhong) => true,
            (TrangThaiKHV.ChoDuyet, TrangThaiKHV.DaDuyet, VaiTroHeThong.LanhDao) => true,
            (TrangThaiKHV.ChoDuyet, TrangThaiKHV.TuChoi, VaiTroHeThong.LanhDao) => true,
            (TrangThaiKHV.TuChoi, TrangThaiKHV.Nhap, VaiTroHeThong.TruongPhong) => true,
            _ => false
        };

        if (!allowed)
            throw new DomainValidationException(
                $"Capital plan transition from {plan.TrangThai} to {targetStatus} is not allowed for role {currentUser.VaiTro}.",
                400);

        if (targetStatus == TrangThaiKHV.ChoDuyet || targetStatus == TrangThaiKHV.DaDuyet)
        {
            if (!plan.DuAn.ChoPhepLapKeHoachVaKyHD())
                throw new DomainValidationException(
                    $"Project must be in PheDuyet or DangThucHien to submit/approve capital plans (current: {plan.DuAn.TrangThai}).",
                    400);

            var otherActiveTotal = await _db.KeHoachVons
                .Where(kh => kh.MaDuAn == plan.MaDuAn && kh.MaKeHoachVon != id && kh.TrangThai != TrangThaiKHV.TuChoi)
                .SumAsync(kh => (decimal?)kh.SoVonPhanBo, cancellationToken) ?? 0m;

            if (otherActiveTotal + plan.SoVonPhanBo > plan.DuAn.TongVonDuToan)
                throw new DomainValidationException(
                    "Total annual capital plans exceed project total estimated capital (BR-03).",
                    400);
        }

        plan.TrangThai = targetStatus;
        await _db.SaveChangesAsync(cancellationToken);

        return ToCapitalPlanDto(plan);
    }

    public async Task<IReadOnlyList<EligibleAcceptanceDto>> GetEligibleAcceptancesAsync(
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

        var acceptances = await _db.NghiemThus
            .AsNoTracking()
            .Where(nt => nt.HangMuc.MaHopDong == maHopDong && nt.KetQua == KetQuaNghiemThu.Dat)
            .Include(nt => nt.HangMuc)
            .Include(nt => nt.CanCuGiaiNgans)
                .ThenInclude(cc => cc.GiaiNgan)
            .OrderBy(nt => nt.NgayNghiemThu)
            .ThenBy(nt => nt.MaNghiemThu)
            .ToListAsync(cancellationToken);

        var result = new List<EligibleAcceptanceDto>();
        foreach (var nt in acceptances)
        {
            var eligibleValue = Math.Round(nt.KhoiLuongNT * nt.HangMuc.DonGiaDuToan, 2, MidpointRounding.AwayFromZero);
            var allocated = nt.CanCuGiaiNgans
                .Where(cc => cc.GiaiNgan.CoTinhVaoHanMuc())
                .Sum(cc => cc.SoTienCanCu);
            var remaining = eligibleValue - allocated;

            if (remaining > 0)
            {
                result.Add(new EligibleAcceptanceDto(
                    nt.MaNghiemThu,
                    nt.MaHangMuc,
                    nt.HangMuc.TenHangMuc,
                    nt.NgayNghiemThu,
                    nt.KhoiLuongNT,
                    nt.HangMuc.DonGiaDuToan,
                    eligibleValue,
                    allocated,
                    remaining));
            }
        }

        return result;
    }

    public async Task<IReadOnlyList<DisbursementDto>> GetDisbursementsAsync(
        CurrentUserInfo currentUser,
        string? maDuAn,
        string? maHopDong,
        string? maKeHoachVon,
        TrangThaiGiaiNgan? trangThai,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyDisbursementScope(_db.GiaiNgans.AsNoTracking(), currentUser)
            .Include(gn => gn.HopDong)
                .ThenInclude(hd => hd.DuAn)
            .Include(gn => gn.KeHoachVon)
            .Include(gn => gn.CanCuGiaiNgans)
                .ThenInclude(cc => cc.NghiemThu)
                    .ThenInclude(nt => nt.HangMuc)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(maDuAn))
            query = query.Where(gn => gn.HopDong.MaDuAn == maDuAn);

        if (!string.IsNullOrWhiteSpace(maHopDong))
            query = query.Where(gn => gn.MaHopDong == maHopDong);

        if (!string.IsNullOrWhiteSpace(maKeHoachVon))
            query = query.Where(gn => gn.MaKeHoachVon == maKeHoachVon);

        if (trangThai.HasValue)
            query = query.Where(gn => gn.TrangThai == trangThai.Value);

        var items = await query
            .OrderByDescending(gn => gn.NgayGiaiNgan)
            .ThenByDescending(gn => gn.MaGiaiNgan)
            .ToListAsync(cancellationToken);

        return items.Select(ToDisbursementDto).ToList();
    }

    public async Task<DisbursementDto> GetDisbursementByIdAsync(
        string id,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var gn = await _db.GiaiNgans
            .AsNoTracking()
            .Include(x => x.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .Include(x => x.KeHoachVon)
            .Include(x => x.CanCuGiaiNgans)
                .ThenInclude(cc => cc.NghiemThu)
                    .ThenInclude(nt => nt.HangMuc)
            .FirstOrDefaultAsync(x => x.MaGiaiNgan == id, cancellationToken)
            ?? throw new DomainValidationException("Disbursement not found.", 404);

        EnsureProjectInScope(gn.HopDong.DuAn, currentUser);
        return ToDisbursementDto(gn);
    }

    public async Task<DisbursementDto> CreateDisbursementAsync(
        CreateDisbursementRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        if (request.SoTienGiaiNgan <= 0)
            throw new DomainValidationException("Disbursement amount must be greater than 0.", 400);

        if (request.CanCus is null || request.CanCus.Count == 0)
            throw new DomainValidationException("At least one passed acceptance record is required as basis (BR-07).", 400);

        var phuongThuc = request.PhuongThucTT.Trim();
        if (string.IsNullOrWhiteSpace(phuongThuc))
            throw new DomainValidationException("Payment method is required.", 400);

        var duplicateBasis = request.CanCus
            .GroupBy(c => c.MaNghiemThu)
            .Any(g => g.Count() > 1);
        if (duplicateBasis)
            throw new DomainValidationException("Duplicate acceptance record in disbursement basis.", 400);

        if (request.CanCus.Any(c => c.SoTienCanCu <= 0))
            throw new DomainValidationException("Each basis allocation amount must be greater than 0.", 400);

        var sumBasis = Math.Round(request.CanCus.Sum(c => c.SoTienCanCu), 2, MidpointRounding.AwayFromZero);
        if (sumBasis != Math.Round(request.SoTienGiaiNgan, 2, MidpointRounding.AwayFromZero))
            throw new DomainValidationException(
                "Sum of basis allocation amounts must equal disbursement amount (BR-07).",
                400);

        string createdId;
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var hopDong = await _db.HopDongs
                .Include(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
                .Include(hd => hd.GiaiNgans)
                .FirstOrDefaultAsync(hd => hd.MaHopDong == request.MaHopDong, cancellationToken)
                ?? throw new DomainValidationException("Contract not found.", 404);

            EnsureAssignedToProject(hopDong.DuAn, currentUser);

            if (!hopDong.DuAn.ChoPhepGiaiNgan())
                throw new DomainValidationException(
                    $"Disbursement is only allowed when project is DangThucHien (current: {hopDong.DuAn.TrangThai}).",
                    400);

            if (!hopDong.ConHieuLucTai(request.NgayGiaiNgan))
                throw new DomainValidationException(
                    "Disbursement date must fall within contract effective period (BR-09).",
                    400);

            var keHoachVon = await _db.KeHoachVons
                .Include(kh => kh.GiaiNgans)
                .FirstOrDefaultAsync(kh => kh.MaKeHoachVon == request.MaKeHoachVon, cancellationToken)
                ?? throw new DomainValidationException("Capital plan not found.", 404);

            if (keHoachVon.MaDuAn != hopDong.MaDuAn)
                throw new DomainValidationException("Capital plan does not belong to the contract's project (BR-07).", 400);

            if (keHoachVon.TrangThai != TrangThaiKHV.DaDuyet)
                throw new DomainValidationException("Capital plan must be approved (DaDuyet) before disbursement (BR-07).", 400);

            if (keHoachVon.Nam != request.NgayGiaiNgan.Year)
                throw new DomainValidationException(
                    $"Disbursement year ({request.NgayGiaiNgan.Year}) must match capital plan year ({keHoachVon.Nam}) (BR-09).",
                    400);

            // Check contract remaining balance
            var contractDisbursed = hopDong.GiaiNgans
                .Where(gn => gn.CoTinhVaoHanMuc())
                .Sum(gn => gn.SoTienGiaiNgan);
            var contractBalance = hopDong.GiaTriHopDong - contractDisbursed;
            if (request.SoTienGiaiNgan > contractBalance)
                throw new DomainValidationException("Disbursement amount exceeds remaining contract balance (BR-07).", 400);

            // Check capital plan remaining quota
            var planDisbursed = keHoachVon.GiaiNgans
                .Where(gn => gn.CoTinhVaoHanMuc())
                .Sum(gn => gn.SoTienGiaiNgan);
            var planBalance = keHoachVon.SoVonPhanBo - planDisbursed;
            if (request.SoTienGiaiNgan > planBalance)
                throw new DomainValidationException("Disbursement amount exceeds remaining annual capital plan quota (BR-07).", 400);

            // Validate every acceptance basis
            var acceptanceIds = request.CanCus.Select(c => c.MaNghiemThu).ToList();
            var acceptances = await _db.NghiemThus
                .Where(nt => acceptanceIds.Contains(nt.MaNghiemThu))
                .Include(nt => nt.HangMuc)
                .Include(nt => nt.CanCuGiaiNgans)
                    .ThenInclude(cc => cc.GiaiNgan)
                .ToDictionaryAsync(nt => nt.MaNghiemThu, cancellationToken);

            foreach (var item in request.CanCus)
            {
                if (!acceptances.TryGetValue(item.MaNghiemThu, out var nt))
                    throw new DomainValidationException($"Acceptance record {item.MaNghiemThu} not found.", 404);

                if (nt.HangMuc.MaHopDong != hopDong.MaHopDong)
                    throw new DomainValidationException(
                        $"Acceptance record {item.MaNghiemThu} does not belong to contract {hopDong.MaHopDong} (BR-07).",
                        400);

                if (nt.KetQua != KetQuaNghiemThu.Dat)
                    throw new DomainValidationException(
                        $"Acceptance record {item.MaNghiemThu} did not pass (KetQua != Dat) (BR-07).",
                        400);

                var eligibleValue = Math.Round(nt.KhoiLuongNT * nt.HangMuc.DonGiaDuToan, 2, MidpointRounding.AwayFromZero);
                var alreadyAllocated = nt.CanCuGiaiNgans
                    .Where(cc => cc.GiaiNgan.CoTinhVaoHanMuc())
                    .Sum(cc => cc.SoTienCanCu);

                if (alreadyAllocated + item.SoTienCanCu > eligibleValue)
                    throw new DomainValidationException(
                        $"Allocation for acceptance {item.MaNghiemThu} exceeds eligible payment value (BR-05, BR-07).",
                        400);
            }

            var year = request.NgayGiaiNgan.Year;
            var prefix = $"GN-{year}-";
            var lastCode = await _db.GiaiNgans
                .Where(gn => gn.MaGiaiNgan.StartsWith(prefix))
                .OrderByDescending(gn => gn.MaGiaiNgan.Length)
                .ThenByDescending(gn => gn.MaGiaiNgan)
                .Select(gn => gn.MaGiaiNgan)
                .FirstOrDefaultAsync(cancellationToken);

            var disbursement = new GiaiNgan
            {
                MaGiaiNgan = CodeGenerator.NextYearlyCode("GN", year, lastCode),
                MaHopDong = hopDong.MaHopDong,
                MaKeHoachVon = keHoachVon.MaKeHoachVon,
                SoTienGiaiNgan = request.SoTienGiaiNgan,
                PhuongThucTT = phuongThuc,
                TrangThai = TrangThaiGiaiNgan.DangXuLy,
                NoiDung = string.IsNullOrWhiteSpace(request.NoiDung) ? null : request.NoiDung.Trim(),
                NgayGiaiNgan = request.NgayGiaiNgan
            };

            foreach (var item in request.CanCus)
            {
                disbursement.CanCuGiaiNgans.Add(new CanCuGiaiNgan
                {
                    MaGiaiNgan = disbursement.MaGiaiNgan,
                    MaNghiemThu = item.MaNghiemThu,
                    SoTienCanCu = item.SoTienCanCu
                });
            }

            _db.GiaiNgans.Add(disbursement);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            createdId = disbursement.MaGiaiNgan;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }

        return await GetDisbursementByIdAsync(createdId, currentUser, cancellationToken);
    }

    public async Task<DisbursementDto> UpdateDisbursementStatusAsync(
        string id,
        TrangThaiGiaiNgan targetStatus,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var gn = await _db.GiaiNgans
            .Include(x => x.HopDong)
                .ThenInclude(hd => hd.DuAn)
                    .ThenInclude(da => da.PhanBos)
            .Include(x => x.KeHoachVon)
            .Include(x => x.CanCuGiaiNgans)
                .ThenInclude(cc => cc.NghiemThu)
                    .ThenInclude(nt => nt.HangMuc)
            .FirstOrDefaultAsync(x => x.MaGiaiNgan == id, cancellationToken)
            ?? throw new DomainValidationException("Disbursement not found.", 404);

        EnsureAssignedToProject(gn.HopDong.DuAn, currentUser);

        if (!gn.HopDong.DuAn.ChoPhepCapNhatGiaiNgan())
            throw new DomainValidationException(
                $"Disbursement status cannot be updated when project is in status {gn.HopDong.DuAn.TrangThai}.",
                400);

        if (gn.TrangThai != TrangThaiGiaiNgan.DangXuLy)
            throw new DomainValidationException(
                $"Cannot modify finalized disbursement status ({gn.TrangThai}) (BR-08).",
                400);

        if (targetStatus != TrangThaiGiaiNgan.ThanhCong && targetStatus != TrangThaiGiaiNgan.GiaoDichLoi)
            throw new DomainValidationException(
                "Disbursement can only transition from DangXuLy to ThanhCong or GiaoDichLoi (BR-08).",
                400);

        gn.TrangThai = targetStatus;
        await _db.SaveChangesAsync(cancellationToken);

        return ToDisbursementDto(gn);
    }

    private static IQueryable<KeHoachVon> ApplyPlanScope(IQueryable<KeHoachVon> query, CurrentUserInfo user) =>
        user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => query,
            VaiTroHeThong.TruongPhong => query.Where(kh => kh.DuAn.MaPhong == user.MaPhongBan),
            VaiTroHeThong.CanBoDuAn => query.Where(kh => kh.DuAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien)),
            _ => query.Where(_ => false)
        };

    private static IQueryable<GiaiNgan> ApplyDisbursementScope(IQueryable<GiaiNgan> query, CurrentUserInfo user) =>
        user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => query,
            VaiTroHeThong.TruongPhong => query.Where(gn => gn.HopDong.DuAn.MaPhong == user.MaPhongBan),
            VaiTroHeThong.CanBoDuAn => query.Where(gn => gn.HopDong.DuAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien)),
            _ => query.Where(_ => false)
        };

    private static void EnsureProjectInScope(DuAn duAn, CurrentUserInfo user)
    {
        var allowed = user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => true,
            VaiTroHeThong.TruongPhong => duAn.MaPhong == user.MaPhongBan,
            VaiTroHeThong.CanBoDuAn => duAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien),
            _ => false
        };
        if (!allowed)
            throw new DomainValidationException("Access denied for this project.", 403);
    }

    private static void EnsureAssignedToProject(DuAn duAn, CurrentUserInfo user)
    {
        if (!duAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien))
            throw new DomainValidationException("Access denied: you are not assigned to this project (BR-13).", 403);
    }

    private static CapitalPlanDto ToCapitalPlanDto(KeHoachVon kh)
    {
        var disbursed = kh.GiaiNgans
            .Where(gn => gn.CoTinhVaoHanMuc())
            .Sum(gn => gn.SoTienGiaiNgan);
        return new CapitalPlanDto(
            kh.MaKeHoachVon,
            kh.MaDuAn,
            kh.DuAn.TenDuAn,
            kh.Nam,
            kh.SoVonPhanBo,
            kh.TrangThai,
            disbursed,
            kh.SoVonPhanBo - disbursed);
    }

    private static DisbursementDto ToDisbursementDto(GiaiNgan gn) => new(
        gn.MaGiaiNgan,
        gn.MaHopDong,
        gn.HopDong.TenHopDong,
        gn.HopDong.MaDuAn,
        gn.HopDong.DuAn.TenDuAn,
        gn.HopDong.DuAn.TrangThai,
        gn.MaKeHoachVon,
        gn.KeHoachVon.Nam,
        gn.SoTienGiaiNgan,
        gn.PhuongThucTT,
        gn.TrangThai,
        gn.NoiDung,
        gn.NgayGiaiNgan,
        gn.CanCuGiaiNgans.Select(cc => new DisbursementBasisDto(
            cc.MaNghiemThu,
            cc.NghiemThu.MaHangMuc,
            cc.NghiemThu.HangMuc.TenHangMuc,
            cc.SoTienCanCu)).ToList());
}
