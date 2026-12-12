-- ============================================================================
-- Du lieu mau Phase 1 (5 vai tro RBAC, 2 phong ban, 2 doi tac, 2 du an)
-- Mat khau mac dinh cho 5 tai khoan mau: password
-- ============================================================================

SET NAMES utf8mb4;
USE qlda_dautucong;

-- 1. PhongBan (TruongPhong = NULL khi khoi tao)
INSERT INTO PhongBan (MaPhong, TenPhong, TruongPhong) VALUES
('PB-001', N'Phòng Kế hoạch - Đầu tư', NULL),
('PB-002', N'Phòng Kỹ thuật - Giám sát', NULL);

-- 2. ThanhVien
INSERT INTO ThanhVien (MaThanhVien, MaPhongBan, HoTen, SoDienThoai) VALUES
('TV-001', 'PB-001', N'Phạm Văn Minh',   '0901000001'),
('TV-002', 'PB-001', N'Kiều Viết Thiệu', '0901000002'),
('TV-003', 'PB-001', N'Phạm Hồng Phúc',  '0901000003'),
('TV-004', 'PB-002', N'Phạm Ngọc Thành', '0901000004'),
('TV-005', 'PB-002', N'Khổng Trọng Bằng','0901000005');

-- Cap nhat TruongPhong
UPDATE PhongBan SET TruongPhong = 'TV-003' WHERE MaPhong = 'PB-001';
UPDATE PhongBan SET TruongPhong = 'TV-004' WHERE MaPhong = 'PB-002';

-- 3. TaiKhoan (bcrypt hash cho "password")
INSERT INTO TaiKhoan (MaTaiKhoan, MaThanhVien, TenDangNhap, MatKhauHash, VaiTroHeThong, TrangThai, SoLanSai, KhoaDen) VALUES
('TK-001', 'TV-001', 'admin',       '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'Admin',       TRUE, 0, NULL),
('TK-002', 'TV-002', 'lanhdao',     '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'LanhDao',     TRUE, 0, NULL),
('TK-003', 'TV-003', 'truongphong', '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'TruongPhong', TRUE, 0, NULL),
('TK-004', 'TV-004', 'canbo',       '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'CanBoDuAn',   TRUE, 0, NULL),
('TK-005', 'TV-005', 'thanhvien',   '$2a$10$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy', 'ThanhVien',   TRUE, 0, NULL);

-- 4. ChuDauTu
INSERT INTO ChuDauTu (MaChuDauTu, TenChuDauTu, MaSoThue, DiaChi, SoDienThoai, Email, NguoiDaiDien) VALUES
('CDT-001', N'Sở Giao thông Vận tải Hà Nội', '0101234561', N'Số 2 Phùng Hưng, Hà Đông, Hà Nội', '02438251001', 'sogtvt@hanoi.gov.vn', N'Nguyễn Văn An'),
('CDT-002', N'Sở Xây dựng Hà Nội',           '0101234562', N'Số 52 Lê Đại Hành, Hai Bà Trưng, Hà Nội', '02439762002', 'soxd@hanoi.gov.vn', N'Trần Thị Bình');

-- 5. NhaThau
INSERT INTO NhaThau (MaNhaThau, TenNhaThau, MaSoThue, DiaChi, SoDienThoai, Email, NguoiDaiDien, LinhVuc) VALUES
('NT-001', N'Tổng Công ty Xây dựng Công trình Giao thông 1', '0100105001', N'623 La Thành, Ba Đình, Hà Nội', '02438350001', 'contact@cienco1.vn', N'Lê Hoàng Nam', N'Giao thông'),
('NT-002', N'Công ty Cổ phần Xây dựng Hạ tầng Đô thị',       '0100105002', N'18 Phạm Hùng, Nam Từ Liêm, Hà Nội', '02437680002', 'info@hatangdothi.vn', N'Vũ Minh Tuấn', N'Hạ tầng kỹ thuật');

-- 6. DuAn
INSERT INTO DuAn (MaDuAn, TenDuAn, NgayBatDau, NgayKetThuc, DiaDiem, TrangThai, TongVonDuToan, MaChuDauTu, MaPhong) VALUES
('DA-2026-001', N'Nâng cấp tuyến đường vành đai 2.5 đoạn Đầm Hồng - Quốc lộ 1A', '2026-01-15', '2027-12-31', N'Quận Hoàng Mai, Hà Nội', 'DangThucHien', 120000000000.00, 'CDT-001', 'PB-001'),
('DA-2026-002', N'Cải tạo hệ thống thoát nước lưu vực sông Tô Lịch',            '2026-03-01', '2028-06-30', N'Quận Thanh Xuân, Hà Nội', 'ChuanBi',      85000000000.00, 'CDT-002', 'PB-002');
