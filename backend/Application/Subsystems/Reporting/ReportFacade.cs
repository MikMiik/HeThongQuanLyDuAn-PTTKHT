using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.Reporting;

/// <summary>
/// Facade Pattern (F7 Reporting): tong hop chi-doc du lieu tu cac phan he F2, F3, F4, F5
/// phuc vu Dashboard (UI-02) va 6 mau bao cao dieu hanh (UI-06, BR-10, BR-13, BR-14).
/// </summary>
public class ReportFacade : IReportService
{
    private readonly QldaDbContext _db;

    public ReportFacade(QldaDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardDto> GetDashboardAsync(
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var currentYear = today.Year;

        var projects = await ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .Include(da => da.ChuDauTu)
            .Include(da => da.HopDongs)
                .ThenInclude(hd => hd.GiaiNgans)
            .ToListAsync(cancellationToken);

        var projectIds = projects.Select(p => p.MaDuAn).ToHashSet();

        var totalCapital = projects.Sum(p => p.TongVonDuToan);
        var allDisbursements = projects.SelectMany(p => p.HopDongs).SelectMany(hd => hd.GiaiNgans).ToList();
        var totalPaid = allDisbursements
            .Where(gn => gn.TrangThai == TrangThaiGiaiNgan.ThanhCong)
            .Sum(gn => gn.SoTienGiaiNgan);
        var totalPending = allDisbursements
            .Where(gn => gn.TrangThai == TrangThaiGiaiNgan.DangXuLy)
            .Sum(gn => gn.SoTienGiaiNgan);

        var statusCounts = Enum.GetValues<TrangThaiDuAn>()
            .Select(st => new StatusCountDto(st, projects.Count(p => p.TrangThai == st)))
            .ToList();

        var quarterly = BuildQuarterly(
            allDisbursements.Where(gn => gn.NgayGiaiNgan.Year == currentYear),
            currentYear);

        var recentProjects = projects
            .OrderByDescending(p => p.MaDuAn)
            .Take(5)
            .Select(p => new RecentProjectSummaryDto(
                p.MaDuAn,
                p.TenDuAn,
                p.ChuDauTu.TenChuDauTu,
                p.TrangThai,
                p.TongVonDuToan,
                p.HopDongs.SelectMany(hd => hd.GiaiNgans)
                    .Where(gn => gn.TrangThai == TrangThaiGiaiNgan.ThanhCong)
                    .Sum(gn => gn.SoTienGiaiNgan)))
            .ToList();

        var expiring = await GetExpiringContractsInternalAsync(projectIds, 30, today, cancellationToken);
        var soonCount = expiring.Count(c => c.TinhTrang == "SapHetHan");
        var overdueCount = expiring.Count(c => c.TinhTrang == "QuaHan");

        return new DashboardDto(
            projects.Count,
            totalCapital,
            totalPaid,
            totalPending,
            soonCount,
            overdueCount,
            statusCounts,
            quarterly,
            recentProjects,
            expiring.Take(5).ToList());
    }

    public async Task<IReadOnlyList<CapitalByInvestorDto>> GetCapitalByInvestorAsync(
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var projects = await ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .Include(da => da.ChuDauTu)
            .Include(da => da.HopDongs)
                .ThenInclude(hd => hd.GiaiNgans)
            .ToListAsync(cancellationToken);

        return projects
            .GroupBy(p => new { p.MaChuDauTu, p.ChuDauTu.TenChuDauTu })
            .Select(g =>
            {
                var disbursements = g.SelectMany(p => p.HopDongs).SelectMany(hd => hd.GiaiNgans).ToList();
                return new CapitalByInvestorDto(
                    g.Key.MaChuDauTu,
                    g.Key.TenChuDauTu,
                    g.Count(),
                    g.Sum(p => p.TongVonDuToan),
                    disbursements.Where(d => d.TrangThai == TrangThaiGiaiNgan.ThanhCong).Sum(d => d.SoTienGiaiNgan),
                    disbursements.Where(d => d.TrangThai == TrangThaiGiaiNgan.DangXuLy).Sum(d => d.SoTienGiaiNgan));
            })
            .OrderByDescending(x => x.TongVonDuToan)
            .ToList();
    }

    public async Task<IReadOnlyList<QuarterlyDisbursementDto>> GetQuarterlyDisbursementAsync(
        CurrentUserInfo currentUser,
        int year,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .SelectMany(da => da.HopDongs)
            .SelectMany(hd => hd.GiaiNgans)
            .Where(gn => gn.NgayGiaiNgan.Year == year);

        var items = await query.ToListAsync(cancellationToken);
        return BuildQuarterly(items, year);
    }

    public async Task<IReadOnlyList<ProjectProgressReportDto>> GetProjectProgressAsync(
        CurrentUserInfo currentUser,
        string? maChuDauTu,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser);
        if (!string.IsNullOrWhiteSpace(maChuDauTu))
            query = query.Where(da => da.MaChuDauTu == maChuDauTu);

        var projects = await query
            .Include(da => da.ChuDauTu)
            .Include(da => da.HopDongs)
                .ThenInclude(hd => hd.GiaiNgans)
            .OrderBy(da => da.MaDuAn)
            .ToListAsync(cancellationToken);

        return projects.Select(p =>
        {
            var disbursements = p.HopDongs.SelectMany(hd => hd.GiaiNgans).ToList();
            var paid = disbursements
                .Where(d => d.TrangThai == TrangThaiGiaiNgan.ThanhCong)
                .Sum(d => d.SoTienGiaiNgan);
            var pending = disbursements
                .Where(d => d.TrangThai == TrangThaiGiaiNgan.DangXuLy)
                .Sum(d => d.SoTienGiaiNgan);
            var rate = p.TongVonDuToan > 0
                ? Math.Round(paid / p.TongVonDuToan * 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;

            return new ProjectProgressReportDto(
                p.MaDuAn,
                p.TenDuAn,
                p.ChuDauTu.TenChuDauTu,
                p.TrangThai,
                p.TongVonDuToan,
                paid,
                pending,
                rate);
        }).ToList();
    }

    public async Task<IReadOnlyList<FailedWorkItemReportDto>> GetFailedWorkItemsAsync(
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var allowedProjectIds = await ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .Select(da => da.MaDuAn)
            .ToListAsync(cancellationToken);

        return await _db.NghiemThus
            .AsNoTracking()
            .Where(nt => nt.KetQua == KetQuaNghiemThu.KhongDat && allowedProjectIds.Contains(nt.HangMuc.HopDong.MaDuAn))
            .OrderByDescending(nt => nt.NgayNghiemThu)
            .Select(nt => new FailedWorkItemReportDto(
                nt.MaNghiemThu,
                nt.NgayNghiemThu,
                nt.MaHangMuc,
                nt.HangMuc.TenHangMuc,
                nt.HangMuc.MaHopDong,
                nt.HangMuc.HopDong.MaDuAn,
                nt.HangMuc.HopDong.DuAn.TenDuAn,
                nt.HangMuc.HopDong.NhaThau.TenNhaThau,
                nt.KhoiLuongNT,
                nt.HaoHut))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ContractorCompletionReportDto>> GetContractorCompletionAsync(
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var allowedProjectIds = await ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .Select(da => da.MaDuAn)
            .ToListAsync(cancellationToken);

        var contractors = await _db.NhaThaus
            .AsNoTracking()
            .Include(nt => nt.HopDongs.Where(hd => allowedProjectIds.Contains(hd.MaDuAn)))
                .ThenInclude(hd => hd.HangMucs)
            .OrderBy(nt => nt.MaNhaThau)
            .ToListAsync(cancellationToken);

        return contractors
            .Where(nt => nt.HopDongs.Count > 0 || currentUser.VaiTro == VaiTroHeThong.LanhDao)
            .Select(nt =>
            {
                var items = nt.HopDongs.SelectMany(hd => hd.HangMucs).ToList();
                var total = items.Count;
                var completed = items.Count(hm => hm.TrangThai == TrangThaiHangMuc.HoanThanh);
                var rate = total > 0
                    ? Math.Round((decimal)completed / total * 100m, 2, MidpointRounding.AwayFromZero)
                    : 0m;
                var note = total == 0 ? "Chưa có hạng mục" : null;

                return new ContractorCompletionReportDto(
                    nt.MaNhaThau,
                    nt.TenNhaThau,
                    nt.HopDongs.Count,
                    completed,
                    total,
                    rate,
                    note);
            })
            .ToList();
    }

    public async Task<IReadOnlyList<ExpiringContractReportDto>> GetExpiringContractsAsync(
        CurrentUserInfo currentUser,
        int days,
        CancellationToken cancellationToken = default)
    {
        var allowedProjectIds = (await ApplyProjectScope(_db.DuAns.AsNoTracking(), currentUser)
            .Select(da => da.MaDuAn)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        return await GetExpiringContractsInternalAsync(
            allowedProjectIds,
            days > 0 ? days : 30,
            DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);
    }

    private async Task<IReadOnlyList<ExpiringContractReportDto>> GetExpiringContractsInternalAsync(
        HashSet<string> allowedProjectIds,
        int days,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var threshold = today.AddDays(days);

        var contracts = await _db.HopDongs
            .AsNoTracking()
            .Where(hd => allowedProjectIds.Contains(hd.MaDuAn) && hd.NgayHetHan <= threshold)
            .Include(hd => hd.DuAn)
            .Include(hd => hd.NhaThau)
            .OrderBy(hd => hd.NgayHetHan)
            .ToListAsync(cancellationToken);

        return contracts.Select(hd =>
        {
            var daysLeft = hd.NgayHetHan.DayNumber - today.DayNumber;
            var status = daysLeft < 0 ? "QuaHan" : "SapHetHan";
            return new ExpiringContractReportDto(
                hd.MaHopDong,
                hd.TenHopDong,
                hd.MaDuAn,
                hd.DuAn.TenDuAn,
                hd.NhaThau.TenNhaThau,
                hd.GiaTriHopDong,
                hd.NgayHetHan,
                daysLeft,
                status);
        }).ToList();
    }

    private static IReadOnlyList<QuarterlyDisbursementDto> BuildQuarterly(
        IEnumerable<GiaiNgan> disbursements,
        int year)
    {
        var list = disbursements.ToList();
        return Enumerable.Range(1, 4).Select(q =>
        {
            var inQ = list.Where(d => (d.NgayGiaiNgan.Month - 1) / 3 + 1 == q).ToList();
            var paid = inQ.Where(d => d.TrangThai == TrangThaiGiaiNgan.ThanhCong).ToList();
            var pending = inQ.Where(d => d.TrangThai == TrangThaiGiaiNgan.DangXuLy).ToList();
            return new QuarterlyDisbursementDto(
                q,
                year,
                paid.Sum(d => d.SoTienGiaiNgan),
                pending.Sum(d => d.SoTienGiaiNgan),
                paid.Count,
                pending.Count);
        }).ToList();
    }

    private static IQueryable<DuAn> ApplyProjectScope(IQueryable<DuAn> query, CurrentUserInfo user) =>
        user.VaiTro switch
        {
            VaiTroHeThong.LanhDao or VaiTroHeThong.Admin => query,
            VaiTroHeThong.TruongPhong => query.Where(da => da.MaPhong == user.MaPhongBan),
            VaiTroHeThong.CanBoDuAn or VaiTroHeThong.ThanhVien =>
                query.Where(da => da.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien)),
            _ => query.Where(_ => false)
        };
}
