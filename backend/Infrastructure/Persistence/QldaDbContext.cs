using Microsoft.EntityFrameworkCore;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;

namespace QldaApi.Infrastructure.Persistence;

public class QldaDbContext : DbContext
{
    public QldaDbContext(DbContextOptions<QldaDbContext> options) : base(options) { }

    public DbSet<ChuDauTu> ChuDauTus => Set<ChuDauTu>();
    public DbSet<PhongBan> PhongBans => Set<PhongBan>();
    public DbSet<ThanhVien> ThanhViens => Set<ThanhVien>();
    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<DuAn> DuAns => Set<DuAn>();
    public DbSet<PhanBo> PhanBos => Set<PhanBo>();
    public DbSet<KeHoachVon> KeHoachVons => Set<KeHoachVon>();
    public DbSet<NhaThau> NhaThaus => Set<NhaThau>();
    public DbSet<HopDong> HopDongs => Set<HopDong>();
    public DbSet<HangMuc> HangMucs => Set<HangMuc>();
    public DbSet<NghiemThu> NghiemThus => Set<NghiemThu>();
    public DbSet<NhatKy> NhatKys => Set<NhatKy>();
    public DbSet<GiaiNgan> GiaiNgans => Set<GiaiNgan>();
    public DbSet<CanCuGiaiNgan> CanCuGiaiNgans => Set<CanCuGiaiNgan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. ChuDauTu
        modelBuilder.Entity<ChuDauTu>(e =>
        {
            e.ToTable("ChuDauTu");
            e.HasKey(x => x.MaChuDauTu);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaChuDauTu).HasMaxLength(20);
            e.Property(x => x.TenChuDauTu).HasMaxLength(100).IsRequired();
            e.Property(x => x.MaSoThue).HasMaxLength(20).IsRequired();
            e.Property(x => x.DiaChi).HasMaxLength(255);
            e.Property(x => x.SoDienThoai).HasMaxLength(15);
            e.Property(x => x.Email).HasMaxLength(50);
            e.Property(x => x.NguoiDaiDien).HasMaxLength(50);
            e.HasIndex(x => x.MaSoThue).IsUnique();
        });

        // 2. PhongBan
        modelBuilder.Entity<PhongBan>(e =>
        {
            e.ToTable("PhongBan");
            e.HasKey(x => x.MaPhong);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaPhong).HasMaxLength(20);
            e.Property(x => x.TenPhong).HasMaxLength(100).IsRequired();
            e.Property(x => x.TruongPhong).HasMaxLength(20);
            e.HasIndex(x => x.TenPhong).IsUnique();
            e.HasIndex(x => x.TruongPhong).IsUnique();
            e.HasOne(x => x.TruongPhongNav)
                .WithOne()
                .HasForeignKey<PhongBan>(x => x.TruongPhong)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 3. ThanhVien
        modelBuilder.Entity<ThanhVien>(e =>
        {
            e.ToTable("ThanhVien");
            e.HasKey(x => x.MaThanhVien);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaThanhVien).HasMaxLength(20);
            e.Property(x => x.MaPhongBan).HasMaxLength(20).IsRequired();
            e.Property(x => x.HoTen).HasMaxLength(100).IsRequired();
            e.Property(x => x.SoDienThoai).HasMaxLength(15);
            e.HasIndex(x => x.SoDienThoai).IsUnique();
            e.HasOne(x => x.PhongBan)
                .WithMany(p => p.ThanhViens)
                .HasForeignKey(x => x.MaPhongBan)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 4. TaiKhoan
        modelBuilder.Entity<TaiKhoan>(e =>
        {
            e.ToTable("TaiKhoan", t =>
            {
                t.HasCheckConstraint(
                    "CK_TaiKhoan_VaiTro",
                    "VaiTroHeThong IN ('Admin','LanhDao','TruongPhong','CanBoDuAn','ThanhVien')");
                t.HasCheckConstraint("CK_TaiKhoan_SoLanSai", "SoLanSai >= 0");
            });
            e.HasKey(x => x.MaTaiKhoan);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaTaiKhoan).HasMaxLength(20);
            e.Property(x => x.MaThanhVien).HasMaxLength(20).IsRequired();
            e.Property(x => x.TenDangNhap).HasMaxLength(50).IsRequired();
            e.Property(x => x.MatKhauHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.VaiTroHeThong).HasConversion<string>().HasMaxLength(30).IsRequired();
            e.Property(x => x.TrangThai).HasDefaultValue(true);
            e.Property(x => x.SoLanSai).HasDefaultValue(0);
            e.HasIndex(x => x.MaThanhVien).IsUnique();
            e.HasIndex(x => x.TenDangNhap).IsUnique();
            e.HasOne(x => x.ThanhVien)
                .WithOne(tv => tv.TaiKhoan)
                .HasForeignKey<TaiKhoan>(x => x.MaThanhVien)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 5. DuAn
        modelBuilder.Entity<DuAn>(e =>
        {
            e.ToTable("DuAn", t =>
            {
                t.HasCheckConstraint("CK_DuAn_Ngay", "NgayKetThuc >= NgayBatDau");
                t.HasCheckConstraint("CK_DuAn_Von", "TongVonDuToan > 0");
                t.HasCheckConstraint(
                    "CK_DuAn_TrangThai",
                    "TrangThai IN ('ChuanBi','LapKeHoach','PheDuyet','DangThucHien','TamDung','HoanThanh','QuyetToan','DongDuAn')");
            });
            e.HasKey(x => x.MaDuAn);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaDuAn).HasMaxLength(20);
            e.Property(x => x.TenDuAn).HasMaxLength(255).IsRequired();
            e.Property(x => x.DiaDiem).HasMaxLength(255);
            e.Property(x => x.TrangThai)
                .HasConversion<string>()
                .HasMaxLength(50)
                .HasDefaultValue(TrangThaiDuAn.ChuanBi)
                .IsRequired();
            e.Property(x => x.TongVonDuToan).HasPrecision(18, 2);
            e.Property(x => x.MaChuDauTu).HasMaxLength(20).IsRequired();
            e.Property(x => x.MaPhong).HasMaxLength(20).IsRequired();
            e.HasIndex(x => new { x.MaChuDauTu, x.TrangThai }).HasDatabaseName("IX_DuAn_CDT_TrangThai");
            e.HasOne(x => x.ChuDauTu)
                .WithMany(c => c.DuAns)
                .HasForeignKey(x => x.MaChuDauTu)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.PhongBan)
                .WithMany(p => p.DuAns)
                .HasForeignKey(x => x.MaPhong)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. PhanBo
        modelBuilder.Entity<PhanBo>(e =>
        {
            e.ToTable("PhanBo");
            e.HasKey(x => x.MaPhanBo);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaPhanBo).HasMaxLength(20);
            e.Property(x => x.MaDuAn).HasMaxLength(20).IsRequired();
            e.Property(x => x.MaThanhVien).HasMaxLength(20).IsRequired();
            e.Property(x => x.VaiTro).HasMaxLength(100).IsRequired();
            e.HasIndex(x => new { x.MaDuAn, x.MaThanhVien, x.VaiTro }).IsUnique();
            e.HasOne(x => x.DuAn)
                .WithMany(d => d.PhanBos)
                .HasForeignKey(x => x.MaDuAn)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ThanhVien)
                .WithMany(tv => tv.PhanBos)
                .HasForeignKey(x => x.MaThanhVien)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 7. KeHoachVon
        modelBuilder.Entity<KeHoachVon>(e =>
        {
            e.ToTable("KeHoachVon", t =>
            {
                t.HasCheckConstraint("CK_KeHoachVon_Nam", "Nam >= 2000");
                t.HasCheckConstraint("CK_KeHoachVon_SoVon", "SoVonPhanBo > 0");
                t.HasCheckConstraint(
                    "CK_KeHoachVon_TrangThai",
                    "TrangThai IN ('Nhap','ChoDuyet','DaDuyet','TuChoi')");
            });
            e.HasKey(x => x.MaKeHoachVon);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaKeHoachVon).HasMaxLength(20);
            e.Property(x => x.MaDuAn).HasMaxLength(20).IsRequired();
            e.Property(x => x.SoVonPhanBo).HasPrecision(18, 2);
            e.Property(x => x.TrangThai)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(TrangThaiKHV.Nhap)
                .IsRequired();
            e.HasIndex(x => new { x.MaDuAn, x.Nam }).IsUnique();
            e.HasOne(x => x.DuAn)
                .WithMany(d => d.KeHoachVons)
                .HasForeignKey(x => x.MaDuAn)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 8. NhaThau
        modelBuilder.Entity<NhaThau>(e =>
        {
            e.ToTable("NhaThau");
            e.HasKey(x => x.MaNhaThau);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaNhaThau).HasMaxLength(20);
            e.Property(x => x.TenNhaThau).HasMaxLength(100).IsRequired();
            e.Property(x => x.MaSoThue).HasMaxLength(20).IsRequired();
            e.Property(x => x.DiaChi).HasMaxLength(255);
            e.Property(x => x.SoDienThoai).HasMaxLength(15);
            e.Property(x => x.Email).HasMaxLength(50);
            e.Property(x => x.NguoiDaiDien).HasMaxLength(50);
            e.Property(x => x.LinhVuc).HasMaxLength(50);
            e.HasIndex(x => x.MaSoThue).IsUnique();
        });

        // 9. HopDong
        modelBuilder.Entity<HopDong>(e =>
        {
            e.ToTable("HopDong", t =>
            {
                t.HasCheckConstraint("CK_HopDong_GiaTri", "GiaTriHopDong > 0");
                t.HasCheckConstraint("CK_HopDong_Ngay", "NgayHetHan >= NgayKy");
            });
            e.HasKey(x => x.MaHopDong);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaHopDong).HasMaxLength(20);
            e.Property(x => x.MaDuAn).HasMaxLength(20).IsRequired();
            e.Property(x => x.MaNhaThau).HasMaxLength(20).IsRequired();
            e.Property(x => x.TenHopDong).HasMaxLength(255).IsRequired();
            e.Property(x => x.GiaTriHopDong).HasPrecision(18, 2);
            e.HasIndex(x => x.NgayHetHan).HasDatabaseName("IX_HopDong_HetHan");
            e.HasOne(x => x.DuAn)
                .WithMany(d => d.HopDongs)
                .HasForeignKey(x => x.MaDuAn)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NhaThau)
                .WithMany(n => n.HopDongs)
                .HasForeignKey(x => x.MaNhaThau)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 10. HangMuc
        modelBuilder.Entity<HangMuc>(e =>
        {
            e.ToTable("HangMuc", t =>
            {
                t.HasCheckConstraint("CK_HangMuc_KL", "KhoiLuongDuToan > 0");
                t.HasCheckConstraint("CK_HangMuc_DonGia", "DonGiaDuToan > 0");
                t.HasCheckConstraint(
                    "CK_HangMuc_TrangThai",
                    "TrangThai IN ('ChuaThiCong','DangThiCong','TamDung','HoanThanh')");
            });
            e.HasKey(x => x.MaHangMuc);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaHangMuc).HasMaxLength(20);
            e.Property(x => x.MaHopDong).HasMaxLength(20).IsRequired();
            e.Property(x => x.TenHangMuc).HasMaxLength(255).IsRequired();
            e.Property(x => x.KhoiLuongDuToan).HasPrecision(18, 2);
            e.Property(x => x.DonGiaDuToan).HasPrecision(18, 2);
            e.Property(x => x.TrangThai)
                .HasConversion<string>()
                .HasMaxLength(50)
                .HasDefaultValue(TrangThaiHangMuc.ChuaThiCong)
                .IsRequired();
            e.HasOne(x => x.HopDong)
                .WithMany(h => h.HangMucs)
                .HasForeignKey(x => x.MaHopDong)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 11. NghiemThu
        modelBuilder.Entity<NghiemThu>(e =>
        {
            e.ToTable("NghiemThu", t =>
            {
                t.HasCheckConstraint("CK_NghiemThu_KetQua", "KetQua IN ('Dat','KhongDat')");
                t.HasCheckConstraint("CK_NghiemThu_KL", "KhoiLuongNT > 0");
                t.HasCheckConstraint("CK_NghiemThu_HaoHut", "HaoHut >= 0");
            });
            e.HasKey(x => x.MaNghiemThu);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaNghiemThu).HasMaxLength(20);
            e.Property(x => x.MaHangMuc).HasMaxLength(20).IsRequired();
            e.Property(x => x.KetQua).HasConversion<string>().HasMaxLength(50).IsRequired();
            e.Property(x => x.KhoiLuongNT).HasPrecision(18, 2);
            e.Property(x => x.HaoHut).HasPrecision(18, 2).HasDefaultValue(0m);
            e.Property(x => x.GhiChu).HasMaxLength(500);
            e.HasIndex(x => new { x.MaHangMuc, x.KetQua }).HasDatabaseName("IX_NghiemThu_HM_KetQua");
            e.HasOne(x => x.HangMuc)
                .WithMany(hm => hm.NghiemThus)
                .HasForeignKey(x => x.MaHangMuc)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 12. NhatKy
        modelBuilder.Entity<NhatKy>(e =>
        {
            e.ToTable("NhatKy");
            e.HasKey(x => x.MaNhatKy);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaNhatKy).HasMaxLength(20);
            e.Property(x => x.MaHangMuc).HasMaxLength(20).IsRequired();
            e.Property(x => x.NoiDung).HasMaxLength(1000).IsRequired();
            e.HasIndex(x => new { x.MaHangMuc, x.NgayGhi })
                .HasDatabaseName("IX_NhatKy_HM_NgayGhi")
                .IsDescending(false, true);
            e.HasOne(x => x.HangMuc)
                .WithMany(hm => hm.NhatKys)
                .HasForeignKey(x => x.MaHangMuc)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 13. GiaiNgan
        modelBuilder.Entity<GiaiNgan>(e =>
        {
            e.ToTable("GiaiNgan", t =>
            {
                t.HasCheckConstraint("CK_GiaiNgan_SoTien", "SoTienGiaiNgan > 0");
                t.HasCheckConstraint(
                    "CK_GiaiNgan_TrangThai",
                    "TrangThai IN ('DangXuLy','ThanhCong','GiaoDichLoi')");
            });
            e.HasKey(x => x.MaGiaiNgan);
            e.Ignore(x => x.Id);
            e.Property(x => x.MaGiaiNgan).HasMaxLength(20);
            e.Property(x => x.MaHopDong).HasMaxLength(20).IsRequired();
            e.Property(x => x.MaKeHoachVon).HasMaxLength(20).IsRequired();
            e.Property(x => x.SoTienGiaiNgan).HasPrecision(18, 2);
            e.Property(x => x.PhuongThucTT).HasMaxLength(50).IsRequired();
            e.Property(x => x.TrangThai)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(TrangThaiGiaiNgan.DangXuLy)
                .IsRequired();
            e.Property(x => x.NoiDung).HasMaxLength(500);
            e.HasIndex(x => new { x.MaHopDong, x.TrangThai }).HasDatabaseName("IX_GiaiNgan_HD_TT");
            e.HasIndex(x => new { x.MaKeHoachVon, x.TrangThai, x.NgayGiaiNgan }).HasDatabaseName("IX_GiaiNgan_KHV_TT_Ngay");
            e.HasOne(x => x.HopDong)
                .WithMany(h => h.GiaiNgans)
                .HasForeignKey(x => x.MaHopDong)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.KeHoachVon)
                .WithMany(k => k.GiaiNgans)
                .HasForeignKey(x => x.MaKeHoachVon)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 14. CanCuGiaiNgan
        modelBuilder.Entity<CanCuGiaiNgan>(e =>
        {
            e.ToTable("CanCuGiaiNgan", t =>
            {
                t.HasCheckConstraint("CK_CanCuGiaiNgan_SoTien", "SoTienCanCu > 0");
            });
            e.HasKey(x => new { x.MaGiaiNgan, x.MaNghiemThu });
            e.Property(x => x.MaGiaiNgan).HasMaxLength(20);
            e.Property(x => x.MaNghiemThu).HasMaxLength(20);
            e.Property(x => x.SoTienCanCu).HasPrecision(18, 2);
            e.HasOne(x => x.GiaiNgan)
                .WithMany(g => g.CanCuGiaiNgans)
                .HasForeignKey(x => x.MaGiaiNgan)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.NghiemThu)
                .WithMany(n => n.CanCuGiaiNgans)
                .HasForeignKey(x => x.MaNghiemThu)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
