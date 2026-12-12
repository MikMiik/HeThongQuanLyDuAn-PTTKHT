-- ============================================================================
-- He thong thong tin quan ly du an dau tu cong (MI3120 - Nhom 14)
-- 14 bang chuan 3NF + 6 chi muc B-Tree + ON DELETE RESTRICT (BR-11)
-- ============================================================================

SET NAMES utf8mb4;
SET CHARACTER SET utf8mb4;

CREATE DATABASE IF NOT EXISTS qlda_dautucong
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE qlda_dautucong;

-- 1. ChuDauTu
CREATE TABLE IF NOT EXISTS ChuDauTu (
    MaChuDauTu   VARCHAR(20)  NOT NULL,
    TenChuDauTu  VARCHAR(100) NOT NULL,
    MaSoThue     VARCHAR(20)  NOT NULL,
    DiaChi       VARCHAR(255) NULL,
    SoDienThoai  VARCHAR(15)  NULL,
    Email        VARCHAR(50)  NULL,
    NguoiDaiDien VARCHAR(50)  NULL,
    CONSTRAINT PK_ChuDauTu PRIMARY KEY (MaChuDauTu),
    CONSTRAINT UK_ChuDauTu_MaSoThue UNIQUE (MaSoThue)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 2. PhongBan (FK TruongPhong bo sung sau khi tao bang ThanhVien)
CREATE TABLE IF NOT EXISTS PhongBan (
    MaPhong     VARCHAR(20)  NOT NULL,
    TenPhong    VARCHAR(100) NOT NULL,
    TruongPhong VARCHAR(20)  NULL,
    CONSTRAINT PK_PhongBan PRIMARY KEY (MaPhong),
    CONSTRAINT UK_PhongBan_TenPhong UNIQUE (TenPhong),
    CONSTRAINT UK_PhongBan_TruongPhong UNIQUE (TruongPhong)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 3. ThanhVien
CREATE TABLE IF NOT EXISTS ThanhVien (
    MaThanhVien VARCHAR(20)  NOT NULL,
    MaPhongBan  VARCHAR(20)  NOT NULL,
    HoTen       VARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15)  NULL,
    CONSTRAINT PK_ThanhVien PRIMARY KEY (MaThanhVien),
    CONSTRAINT UK_ThanhVien_SoDienThoai UNIQUE (SoDienThoai),
    CONSTRAINT FK_ThanhVien_PhongBan FOREIGN KEY (MaPhongBan)
        REFERENCES PhongBan (MaPhong) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

ALTER TABLE PhongBan
    ADD CONSTRAINT FK_PhongBan_TruongPhong FOREIGN KEY (TruongPhong)
        REFERENCES ThanhVien (MaThanhVien) ON DELETE RESTRICT;

-- 4. TaiKhoan
CREATE TABLE IF NOT EXISTS TaiKhoan (
    MaTaiKhoan    VARCHAR(20)  NOT NULL,
    MaThanhVien   VARCHAR(20)  NOT NULL,
    TenDangNhap   VARCHAR(50)  NOT NULL,
    MatKhauHash   VARCHAR(255) NOT NULL,
    VaiTroHeThong VARCHAR(30)  NOT NULL,
    TrangThai     BOOLEAN      NOT NULL DEFAULT TRUE,
    SoLanSai      INT          NOT NULL DEFAULT 0,
    KhoaDen       DATETIME     NULL,
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT UK_TaiKhoan_MaThanhVien UNIQUE (MaThanhVien),
    CONSTRAINT UK_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_TaiKhoan_ThanhVien FOREIGN KEY (MaThanhVien)
        REFERENCES ThanhVien (MaThanhVien) ON DELETE RESTRICT,
    CONSTRAINT CK_TaiKhoan_VaiTro CHECK (
        VaiTroHeThong IN ('Admin', 'LanhDao', 'TruongPhong', 'CanBoDuAn', 'ThanhVien')
    ),
    CONSTRAINT CK_TaiKhoan_SoLanSai CHECK (SoLanSai >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 5. DuAn
CREATE TABLE IF NOT EXISTS DuAn (
    MaDuAn        VARCHAR(20)   NOT NULL,
    TenDuAn       VARCHAR(255)  NOT NULL,
    NgayBatDau    DATE          NOT NULL,
    NgayKetThuc   DATE          NOT NULL,
    DiaDiem       VARCHAR(255)  NULL,
    TrangThai     VARCHAR(50)   NOT NULL DEFAULT 'ChuanBi',
    TongVonDuToan DECIMAL(18,2) NOT NULL,
    MaChuDauTu    VARCHAR(20)   NOT NULL,
    MaPhong       VARCHAR(20)   NOT NULL,
    CONSTRAINT PK_DuAn PRIMARY KEY (MaDuAn),
    CONSTRAINT FK_DuAn_ChuDauTu FOREIGN KEY (MaChuDauTu)
        REFERENCES ChuDauTu (MaChuDauTu) ON DELETE RESTRICT,
    CONSTRAINT FK_DuAn_PhongBan FOREIGN KEY (MaPhong)
        REFERENCES PhongBan (MaPhong) ON DELETE RESTRICT,
    CONSTRAINT CK_DuAn_Ngay CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CK_DuAn_Von CHECK (TongVonDuToan > 0),
    CONSTRAINT CK_DuAn_TrangThai CHECK (
        TrangThai IN (
            'ChuanBi', 'LapKeHoach', 'PheDuyet', 'DangThucHien',
            'TamDung', 'HoanThanh', 'QuyetToan', 'DongDuAn'
        )
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 6. PhanBo
CREATE TABLE IF NOT EXISTS PhanBo (
    MaPhanBo    VARCHAR(20)  NOT NULL,
    MaDuAn      VARCHAR(20)  NOT NULL,
    MaThanhVien VARCHAR(20)  NOT NULL,
    VaiTro      VARCHAR(100) NOT NULL,
    NgayBatDau  DATE         NOT NULL,
    CONSTRAINT PK_PhanBo PRIMARY KEY (MaPhanBo),
    CONSTRAINT UK_PhanBo_DuAn_TV_VaiTro UNIQUE (MaDuAn, MaThanhVien, VaiTro),
    CONSTRAINT FK_PhanBo_DuAn FOREIGN KEY (MaDuAn)
        REFERENCES DuAn (MaDuAn) ON DELETE RESTRICT,
    CONSTRAINT FK_PhanBo_ThanhVien FOREIGN KEY (MaThanhVien)
        REFERENCES ThanhVien (MaThanhVien) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 7. KeHoachVon
CREATE TABLE IF NOT EXISTS KeHoachVon (
    MaKeHoachVon VARCHAR(20)   NOT NULL,
    MaDuAn       VARCHAR(20)   NOT NULL,
    Nam          INT           NOT NULL,
    SoVonPhanBo  DECIMAL(18,2) NOT NULL,
    TrangThai    VARCHAR(20)   NOT NULL DEFAULT 'Nhap',
    CONSTRAINT PK_KeHoachVon PRIMARY KEY (MaKeHoachVon),
    CONSTRAINT UK_KeHoachVon_DuAn_Nam UNIQUE (MaDuAn, Nam),
    CONSTRAINT FK_KeHoachVon_DuAn FOREIGN KEY (MaDuAn)
        REFERENCES DuAn (MaDuAn) ON DELETE RESTRICT,
    CONSTRAINT CK_KeHoachVon_Nam CHECK (Nam >= 2000),
    CONSTRAINT CK_KeHoachVon_SoVon CHECK (SoVonPhanBo > 0),
    CONSTRAINT CK_KeHoachVon_TrangThai CHECK (
        TrangThai IN ('Nhap', 'ChoDuyet', 'DaDuyet', 'TuChoi')
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 8. NhaThau
CREATE TABLE IF NOT EXISTS NhaThau (
    MaNhaThau    VARCHAR(20)  NOT NULL,
    TenNhaThau   VARCHAR(100) NOT NULL,
    MaSoThue     VARCHAR(20)  NOT NULL,
    DiaChi       VARCHAR(255) NULL,
    SoDienThoai  VARCHAR(15)  NULL,
    Email        VARCHAR(50)  NULL,
    NguoiDaiDien VARCHAR(50)  NULL,
    LinhVuc      VARCHAR(50)  NULL,
    CONSTRAINT PK_NhaThau PRIMARY KEY (MaNhaThau),
    CONSTRAINT UK_NhaThau_MaSoThue UNIQUE (MaSoThue)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 9. HopDong
CREATE TABLE IF NOT EXISTS HopDong (
    MaHopDong     VARCHAR(20)   NOT NULL,
    MaDuAn        VARCHAR(20)   NOT NULL,
    MaNhaThau     VARCHAR(20)   NOT NULL,
    TenHopDong    VARCHAR(255)  NOT NULL,
    GiaTriHopDong DECIMAL(18,2) NOT NULL,
    NgayKy        DATE          NOT NULL,
    NgayHetHan    DATE          NOT NULL,
    CONSTRAINT PK_HopDong PRIMARY KEY (MaHopDong),
    CONSTRAINT FK_HopDong_DuAn FOREIGN KEY (MaDuAn)
        REFERENCES DuAn (MaDuAn) ON DELETE RESTRICT,
    CONSTRAINT FK_HopDong_NhaThau FOREIGN KEY (MaNhaThau)
        REFERENCES NhaThau (MaNhaThau) ON DELETE RESTRICT,
    CONSTRAINT CK_HopDong_GiaTri CHECK (GiaTriHopDong > 0),
    CONSTRAINT CK_HopDong_Ngay CHECK (NgayHetHan >= NgayKy)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 10. HangMuc (ThanhTien la thuoc tinh dan xuat, tinh dong khi truy van)
CREATE TABLE IF NOT EXISTS HangMuc (
    MaHangMuc       VARCHAR(20)   NOT NULL,
    MaHopDong       VARCHAR(20)   NOT NULL,
    TenHangMuc      VARCHAR(255)  NOT NULL,
    KhoiLuongDuToan DECIMAL(18,2) NOT NULL,
    DonGiaDuToan    DECIMAL(18,2) NOT NULL,
    TrangThai       VARCHAR(50)   NOT NULL DEFAULT 'ChuaThiCong',
    CONSTRAINT PK_HangMuc PRIMARY KEY (MaHangMuc),
    CONSTRAINT FK_HangMuc_HopDong FOREIGN KEY (MaHopDong)
        REFERENCES HopDong (MaHopDong) ON DELETE RESTRICT,
    CONSTRAINT CK_HangMuc_KL CHECK (KhoiLuongDuToan > 0),
    CONSTRAINT CK_HangMuc_DonGia CHECK (DonGiaDuToan > 0),
    CONSTRAINT CK_HangMuc_TrangThai CHECK (
        TrangThai IN ('ChuaThiCong', 'DangThiCong', 'TamDung', 'HoanThanh')
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 11. NghiemThu
CREATE TABLE IF NOT EXISTS NghiemThu (
    MaNghiemThu   VARCHAR(20)   NOT NULL,
    MaHangMuc     VARCHAR(20)   NOT NULL,
    NgayNghiemThu DATE          NOT NULL,
    KetQua        VARCHAR(50)   NOT NULL,
    KhoiLuongNT   DECIMAL(18,2) NOT NULL,
    HaoHut        DECIMAL(18,2) NOT NULL DEFAULT 0,
    GhiChu        VARCHAR(500)  NULL,
    CONSTRAINT PK_NghiemThu PRIMARY KEY (MaNghiemThu),
    CONSTRAINT FK_NghiemThu_HangMuc FOREIGN KEY (MaHangMuc)
        REFERENCES HangMuc (MaHangMuc) ON DELETE RESTRICT,
    CONSTRAINT CK_NghiemThu_KetQua CHECK (KetQua IN ('Dat', 'KhongDat')),
    CONSTRAINT CK_NghiemThu_KL CHECK (KhoiLuongNT > 0),
    CONSTRAINT CK_NghiemThu_HaoHut CHECK (HaoHut >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 12. NhatKy
CREATE TABLE IF NOT EXISTS NhatKy (
    MaNhatKy  VARCHAR(20)   NOT NULL,
    MaHangMuc VARCHAR(20)   NOT NULL,
    NgayGhi   DATE          NOT NULL,
    NoiDung   VARCHAR(1000) NOT NULL,
    CONSTRAINT PK_NhatKy PRIMARY KEY (MaNhatKy),
    CONSTRAINT FK_NhatKy_HangMuc FOREIGN KEY (MaHangMuc)
        REFERENCES HangMuc (MaHangMuc) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 13. GiaiNgan
CREATE TABLE IF NOT EXISTS GiaiNgan (
    MaGiaiNgan     VARCHAR(20)   NOT NULL,
    MaHopDong      VARCHAR(20)   NOT NULL,
    MaKeHoachVon   VARCHAR(20)   NOT NULL,
    SoTienGiaiNgan DECIMAL(18,2) NOT NULL,
    PhuongThucTT   VARCHAR(50)   NOT NULL,
    TrangThai      VARCHAR(20)   NOT NULL DEFAULT 'DangXuLy',
    NoiDung        VARCHAR(500)  NULL,
    NgayGiaiNgan   DATE          NOT NULL,
    CONSTRAINT PK_GiaiNgan PRIMARY KEY (MaGiaiNgan),
    CONSTRAINT FK_GiaiNgan_HopDong FOREIGN KEY (MaHopDong)
        REFERENCES HopDong (MaHopDong) ON DELETE RESTRICT,
    CONSTRAINT FK_GiaiNgan_KeHoachVon FOREIGN KEY (MaKeHoachVon)
        REFERENCES KeHoachVon (MaKeHoachVon) ON DELETE RESTRICT,
    CONSTRAINT CK_GiaiNgan_SoTien CHECK (SoTienGiaiNgan > 0),
    CONSTRAINT CK_GiaiNgan_TrangThai CHECK (
        TrangThai IN ('DangXuLy', 'ThanhCong', 'GiaoDichLoi')
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- 14. CanCuGiaiNgan
CREATE TABLE IF NOT EXISTS CanCuGiaiNgan (
    MaGiaiNgan  VARCHAR(20)   NOT NULL,
    MaNghiemThu VARCHAR(20)   NOT NULL,
    SoTienCanCu DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_CanCuGiaiNgan PRIMARY KEY (MaGiaiNgan, MaNghiemThu),
    CONSTRAINT FK_CanCuGiaiNgan_GiaiNgan FOREIGN KEY (MaGiaiNgan)
        REFERENCES GiaiNgan (MaGiaiNgan) ON DELETE RESTRICT,
    CONSTRAINT FK_CanCuGiaiNgan_NghiemThu FOREIGN KEY (MaNghiemThu)
        REFERENCES NghiemThu (MaNghiemThu) ON DELETE RESTRICT,
    CONSTRAINT CK_CanCuGiaiNgan_SoTien CHECK (SoTienCanCu > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- ============================================================================
-- 6 chi muc B-Tree toi uu truy van (Bang 7 bao cao)
-- ============================================================================
CREATE INDEX IX_DuAn_CDT_TrangThai ON DuAn (MaChuDauTu, TrangThai);
CREATE INDEX IX_HopDong_HetHan ON HopDong (NgayHetHan);
CREATE INDEX IX_NhatKy_HM_NgayGhi ON NhatKy (MaHangMuc, NgayGhi DESC);
CREATE INDEX IX_NghiemThu_HM_KetQua ON NghiemThu (MaHangMuc, KetQua);
CREATE INDEX IX_GiaiNgan_HD_TT ON GiaiNgan (MaHopDong, TrangThai);
CREATE INDEX IX_GiaiNgan_KHV_TT_Ngay ON GiaiNgan (MaKeHoachVon, TrangThai, NgayGiaiNgan);
