using Microsoft.EntityFrameworkCore;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;

namespace QldaApi.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(QldaDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.PhongBans.AnyAsync(cancellationToken))
            return;

        // 1. PhongBan (TruongPhong = null khi khoi tao de tranh vong FK)
        var pb1 = new PhongBan { MaPhong = "PB-001", TenPhong = "Phòng Kế hoạch - Đầu tư", TruongPhong = null };
        var pb2 = new PhongBan { MaPhong = "PB-002", TenPhong = "Phòng Kỹ thuật - Giám sát", TruongPhong = null };
        db.PhongBans.AddRange(pb1, pb2);
        await db.SaveChangesAsync(cancellationToken);

        // 2. ThanhVien
        var members = new[]
        {
            new ThanhVien { MaThanhVien = "TV-001", MaPhongBan = "PB-001", HoTen = "Phạm Văn Minh",    SoDienThoai = "0901000001" },
            new ThanhVien { MaThanhVien = "TV-002", MaPhongBan = "PB-001", HoTen = "Kiều Viết Thiệu",  SoDienThoai = "0901000002" },
            new ThanhVien { MaThanhVien = "TV-003", MaPhongBan = "PB-001", HoTen = "Phạm Hồng Phúc",   SoDienThoai = "0901000003" },
            new ThanhVien { MaThanhVien = "TV-004", MaPhongBan = "PB-002", HoTen = "Phạm Ngọc Thành",  SoDienThoai = "0901000004" },
            new ThanhVien { MaThanhVien = "TV-005", MaPhongBan = "PB-002", HoTen = "Khổng Trọng Bằng", SoDienThoai = "0901000005" }
        };
        db.ThanhViens.AddRange(members);
        await db.SaveChangesAsync(cancellationToken);

        // Cap nhat TruongPhong
        pb1.TruongPhong = "TV-003";
        pb2.TruongPhong = "TV-004";
        await db.SaveChangesAsync(cancellationToken);

        // 3. TaiKhoan (mat khau mac dinh: password)
        var defaultHash = BCrypt.Net.BCrypt.HashPassword("password");
        var accounts = new[]
        {
            new TaiKhoan { MaTaiKhoan = "TK-001", MaThanhVien = "TV-001", TenDangNhap = "admin",       MatKhauHash = defaultHash, VaiTroHeThong = VaiTroHeThong.Admin,       TrangThai = true },
            new TaiKhoan { MaTaiKhoan = "TK-002", MaThanhVien = "TV-002", TenDangNhap = "lanhdao",     MatKhauHash = defaultHash, VaiTroHeThong = VaiTroHeThong.LanhDao,     TrangThai = true },
            new TaiKhoan { MaTaiKhoan = "TK-003", MaThanhVien = "TV-003", TenDangNhap = "truongphong", MatKhauHash = defaultHash, VaiTroHeThong = VaiTroHeThong.TruongPhong, TrangThai = true },
            new TaiKhoan { MaTaiKhoan = "TK-004", MaThanhVien = "TV-004", TenDangNhap = "canbo",       MatKhauHash = defaultHash, VaiTroHeThong = VaiTroHeThong.CanBoDuAn,   TrangThai = true },
            new TaiKhoan { MaTaiKhoan = "TK-005", MaThanhVien = "TV-005", TenDangNhap = "thanhvien",   MatKhauHash = defaultHash, VaiTroHeThong = VaiTroHeThong.ThanhVien,   TrangThai = true }
        };
        db.TaiKhoans.AddRange(accounts);

        // 4. ChuDauTu
        db.ChuDauTus.AddRange(
            new ChuDauTu
            {
                MaChuDauTu = "CDT-001",
                TenChuDauTu = "Sở Giao thông Vận tải Hà Nội",
                MaSoThue = "0101234561",
                DiaChi = "Số 2 Phùng Hưng, Hà Đông, Hà Nội",
                SoDienThoai = "02438251001",
                Email = "sogtvt@hanoi.gov.vn",
                NguoiDaiDien = "Nguyễn Văn An"
            },
            new ChuDauTu
            {
                MaChuDauTu = "CDT-002",
                TenChuDauTu = "Sở Xây dựng Hà Nội",
                MaSoThue = "0101234562",
                DiaChi = "Số 52 Lê Đại Hành, Hai Bà Trưng, Hà Nội",
                SoDienThoai = "02439762002",
                Email = "soxd@hanoi.gov.vn",
                NguoiDaiDien = "Trần Thị Bình"
            });

        // 5. NhaThau
        db.NhaThaus.AddRange(
            new NhaThau
            {
                MaNhaThau = "NT-001",
                TenNhaThau = "Tổng Công ty Xây dựng Công trình Giao thông 1",
                MaSoThue = "0100105001",
                DiaChi = "623 La Thành, Ba Đình, Hà Nội",
                SoDienThoai = "02438350001",
                Email = "contact@cienco1.vn",
                NguoiDaiDien = "Lê Hoàng Nam",
                LinhVuc = "Giao thông"
            },
            new NhaThau
            {
                MaNhaThau = "NT-002",
                TenNhaThau = "Công ty Cổ phần Xây dựng Hạ tầng Đô thị",
                MaSoThue = "0100105002",
                DiaChi = "18 Phạm Hùng, Nam Từ Liêm, Hà Nội",
                SoDienThoai = "02437680002",
                Email = "info@hatangdothi.vn",
                NguoiDaiDien = "Vũ Minh Tuấn",
                LinhVuc = "Hạ tầng kỹ thuật"
            });

        await db.SaveChangesAsync(cancellationToken);

        // 6. DuAn
        db.DuAns.AddRange(
            new DuAn
            {
                MaDuAn = "DA-2026-001",
                TenDuAn = "Nâng cấp tuyến đường vành đai 2.5 đoạn Đầm Hồng - Quốc lộ 1A",
                NgayBatDau = new DateOnly(2026, 1, 15),
                NgayKetThuc = new DateOnly(2027, 12, 31),
                DiaDiem = "Quận Hoàng Mai, Hà Nội",
                TrangThai = TrangThaiDuAn.DangThucHien,
                TongVonDuToan = 120000000000.00m,
                MaChuDauTu = "CDT-001",
                MaPhong = "PB-001"
            },
            new DuAn
            {
                MaDuAn = "DA-2026-002",
                TenDuAn = "Cải tạo hệ thống thoát nước lưu vực sông Tô Lịch",
                NgayBatDau = new DateOnly(2026, 3, 1),
                NgayKetThuc = new DateOnly(2028, 6, 30),
                DiaDiem = "Quận Thanh Xuân, Hà Nội",
                TrangThai = TrangThaiDuAn.ChuanBi,
                TongVonDuToan = 85000000000.00m,
                MaChuDauTu = "CDT-002",
                MaPhong = "PB-002"
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}
