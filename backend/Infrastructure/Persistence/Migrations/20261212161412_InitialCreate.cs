using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QldaApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ChuDauTu",
                columns: table => new
                {
                    MaChuDauTu = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenChuDauTu = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaSoThue = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DiaChi = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NguoiDaiDien = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuDauTu", x => x.MaChuDauTu);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NhaThau",
                columns: table => new
                {
                    MaNhaThau = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenNhaThau = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LinhVuc = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaSoThue = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DiaChi = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NguoiDaiDien = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaThau", x => x.MaNhaThau);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CanCuGiaiNgan",
                columns: table => new
                {
                    MaGiaiNgan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaNghiemThu = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoTienCanCu = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanCuGiaiNgan", x => new { x.MaGiaiNgan, x.MaNghiemThu });
                    table.CheckConstraint("CK_CanCuGiaiNgan_SoTien", "SoTienCanCu > 0");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DuAn",
                columns: table => new
                {
                    MaDuAn = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenDuAn = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayBatDau = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: false),
                    DiaDiem = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TrangThai = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "ChuanBi")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TongVonDuToan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaChuDauTu = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaPhong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuAn", x => x.MaDuAn);
                    table.CheckConstraint("CK_DuAn_Ngay", "NgayKetThuc >= NgayBatDau");
                    table.CheckConstraint("CK_DuAn_TrangThai", "TrangThai IN ('ChuanBi','LapKeHoach','PheDuyet','DangThucHien','TamDung','HoanThanh','QuyetToan','DongDuAn')");
                    table.CheckConstraint("CK_DuAn_Von", "TongVonDuToan > 0");
                    table.ForeignKey(
                        name: "FK_DuAn_ChuDauTu_MaChuDauTu",
                        column: x => x.MaChuDauTu,
                        principalTable: "ChuDauTu",
                        principalColumn: "MaChuDauTu",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HopDong",
                columns: table => new
                {
                    MaHopDong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaDuAn = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaNhaThau = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenHopDong = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    GiaTriHopDong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayKy = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayHetHan = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopDong", x => x.MaHopDong);
                    table.CheckConstraint("CK_HopDong_GiaTri", "GiaTriHopDong > 0");
                    table.CheckConstraint("CK_HopDong_Ngay", "NgayHetHan >= NgayKy");
                    table.ForeignKey(
                        name: "FK_HopDong_DuAn_MaDuAn",
                        column: x => x.MaDuAn,
                        principalTable: "DuAn",
                        principalColumn: "MaDuAn",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDong_NhaThau_MaNhaThau",
                        column: x => x.MaNhaThau,
                        principalTable: "NhaThau",
                        principalColumn: "MaNhaThau",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "KeHoachVon",
                columns: table => new
                {
                    MaKeHoachVon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaDuAn = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    SoVonPhanBo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "Nhap")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeHoachVon", x => x.MaKeHoachVon);
                    table.CheckConstraint("CK_KeHoachVon_Nam", "Nam >= 2000");
                    table.CheckConstraint("CK_KeHoachVon_SoVon", "SoVonPhanBo > 0");
                    table.CheckConstraint("CK_KeHoachVon_TrangThai", "TrangThai IN ('Nhap','ChoDuyet','DaDuyet','TuChoi')");
                    table.ForeignKey(
                        name: "FK_KeHoachVon_DuAn_MaDuAn",
                        column: x => x.MaDuAn,
                        principalTable: "DuAn",
                        principalColumn: "MaDuAn",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HangMuc",
                columns: table => new
                {
                    MaHangMuc = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaHopDong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenHangMuc = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KhoiLuongDuToan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DonGiaDuToan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "ChuaThiCong")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HangMuc", x => x.MaHangMuc);
                    table.CheckConstraint("CK_HangMuc_DonGia", "DonGiaDuToan > 0");
                    table.CheckConstraint("CK_HangMuc_KL", "KhoiLuongDuToan > 0");
                    table.CheckConstraint("CK_HangMuc_TrangThai", "TrangThai IN ('ChuaThiCong','DangThiCong','TamDung','HoanThanh')");
                    table.ForeignKey(
                        name: "FK_HangMuc_HopDong_MaHopDong",
                        column: x => x.MaHopDong,
                        principalTable: "HopDong",
                        principalColumn: "MaHopDong",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GiaiNgan",
                columns: table => new
                {
                    MaGiaiNgan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaHopDong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaKeHoachVon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoTienGiaiNgan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PhuongThucTT = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TrangThai = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "DangXuLy")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NoiDung = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayGiaiNgan = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaiNgan", x => x.MaGiaiNgan);
                    table.CheckConstraint("CK_GiaiNgan_SoTien", "SoTienGiaiNgan > 0");
                    table.CheckConstraint("CK_GiaiNgan_TrangThai", "TrangThai IN ('DangXuLy','ThanhCong','GiaoDichLoi')");
                    table.ForeignKey(
                        name: "FK_GiaiNgan_HopDong_MaHopDong",
                        column: x => x.MaHopDong,
                        principalTable: "HopDong",
                        principalColumn: "MaHopDong",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaiNgan_KeHoachVon_MaKeHoachVon",
                        column: x => x.MaKeHoachVon,
                        principalTable: "KeHoachVon",
                        principalColumn: "MaKeHoachVon",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NghiemThu",
                columns: table => new
                {
                    MaNghiemThu = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaHangMuc = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayNghiemThu = table.Column<DateOnly>(type: "date", nullable: false),
                    KetQua = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    KhoiLuongNT = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HaoHut = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    GhiChu = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NghiemThu", x => x.MaNghiemThu);
                    table.CheckConstraint("CK_NghiemThu_HaoHut", "HaoHut >= 0");
                    table.CheckConstraint("CK_NghiemThu_KetQua", "KetQua IN ('Dat','KhongDat')");
                    table.CheckConstraint("CK_NghiemThu_KL", "KhoiLuongNT > 0");
                    table.ForeignKey(
                        name: "FK_NghiemThu_HangMuc_MaHangMuc",
                        column: x => x.MaHangMuc,
                        principalTable: "HangMuc",
                        principalColumn: "MaHangMuc",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NhatKy",
                columns: table => new
                {
                    MaNhatKy = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaHangMuc = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayGhi = table.Column<DateOnly>(type: "date", nullable: false),
                    NoiDung = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKy", x => x.MaNhatKy);
                    table.ForeignKey(
                        name: "FK_NhatKy_HangMuc_MaHangMuc",
                        column: x => x.MaHangMuc,
                        principalTable: "HangMuc",
                        principalColumn: "MaHangMuc",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PhanBo",
                columns: table => new
                {
                    MaPhanBo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaDuAn = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaThanhVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VaiTro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgayBatDau = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanBo", x => x.MaPhanBo);
                    table.ForeignKey(
                        name: "FK_PhanBo_DuAn_MaDuAn",
                        column: x => x.MaDuAn,
                        principalTable: "DuAn",
                        principalColumn: "MaDuAn",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PhongBan",
                columns: table => new
                {
                    MaPhong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenPhong = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TruongPhong = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongBan", x => x.MaPhong);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ThanhVien",
                columns: table => new
                {
                    MaThanhVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaPhongBan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HoTen = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SoDienThoai = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhVien", x => x.MaThanhVien);
                    table.ForeignKey(
                        name: "FK_ThanhVien_PhongBan_MaPhongBan",
                        column: x => x.MaPhongBan,
                        principalTable: "PhongBan",
                        principalColumn: "MaPhong",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    MaTaiKhoan = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MaThanhVien = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TenDangNhap = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MatKhauHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VaiTroHeThong = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TrangThai = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    SoLanSai = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    KhoaDen = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.MaTaiKhoan);
                    table.CheckConstraint("CK_TaiKhoan_SoLanSai", "SoLanSai >= 0");
                    table.CheckConstraint("CK_TaiKhoan_VaiTro", "VaiTroHeThong IN ('Admin','LanhDao','TruongPhong','CanBoDuAn','ThanhVien')");
                    table.ForeignKey(
                        name: "FK_TaiKhoan_ThanhVien_MaThanhVien",
                        column: x => x.MaThanhVien,
                        principalTable: "ThanhVien",
                        principalColumn: "MaThanhVien",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CanCuGiaiNgan_MaNghiemThu",
                table: "CanCuGiaiNgan",
                column: "MaNghiemThu");

            migrationBuilder.CreateIndex(
                name: "IX_ChuDauTu_MaSoThue",
                table: "ChuDauTu",
                column: "MaSoThue",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DuAn_CDT_TrangThai",
                table: "DuAn",
                columns: new[] { "MaChuDauTu", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_DuAn_MaPhong",
                table: "DuAn",
                column: "MaPhong");

            migrationBuilder.CreateIndex(
                name: "IX_GiaiNgan_HD_TT",
                table: "GiaiNgan",
                columns: new[] { "MaHopDong", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_GiaiNgan_KHV_TT_Ngay",
                table: "GiaiNgan",
                columns: new[] { "MaKeHoachVon", "TrangThai", "NgayGiaiNgan" });

            migrationBuilder.CreateIndex(
                name: "IX_HangMuc_MaHopDong",
                table: "HangMuc",
                column: "MaHopDong");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_HetHan",
                table: "HopDong",
                column: "NgayHetHan");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaDuAn",
                table: "HopDong",
                column: "MaDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaNhaThau",
                table: "HopDong",
                column: "MaNhaThau");

            migrationBuilder.CreateIndex(
                name: "IX_KeHoachVon_MaDuAn_Nam",
                table: "KeHoachVon",
                columns: new[] { "MaDuAn", "Nam" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NghiemThu_HM_KetQua",
                table: "NghiemThu",
                columns: new[] { "MaHangMuc", "KetQua" });

            migrationBuilder.CreateIndex(
                name: "IX_NhaThau_MaSoThue",
                table: "NhaThau",
                column: "MaSoThue",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhatKy_HM_NgayGhi",
                table: "NhatKy",
                columns: new[] { "MaHangMuc", "NgayGhi" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_PhanBo_MaDuAn_MaThanhVien_VaiTro",
                table: "PhanBo",
                columns: new[] { "MaDuAn", "MaThanhVien", "VaiTro" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhanBo_MaThanhVien",
                table: "PhanBo",
                column: "MaThanhVien");

            migrationBuilder.CreateIndex(
                name: "IX_PhongBan_TenPhong",
                table: "PhongBan",
                column: "TenPhong",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhongBan_TruongPhong",
                table: "PhongBan",
                column: "TruongPhong",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_MaThanhVien",
                table: "TaiKhoan",
                column: "MaThanhVien",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_TenDangNhap",
                table: "TaiKhoan",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThanhVien_MaPhongBan",
                table: "ThanhVien",
                column: "MaPhongBan");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhVien_SoDienThoai",
                table: "ThanhVien",
                column: "SoDienThoai",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CanCuGiaiNgan_GiaiNgan_MaGiaiNgan",
                table: "CanCuGiaiNgan",
                column: "MaGiaiNgan",
                principalTable: "GiaiNgan",
                principalColumn: "MaGiaiNgan",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CanCuGiaiNgan_NghiemThu_MaNghiemThu",
                table: "CanCuGiaiNgan",
                column: "MaNghiemThu",
                principalTable: "NghiemThu",
                principalColumn: "MaNghiemThu",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DuAn_PhongBan_MaPhong",
                table: "DuAn",
                column: "MaPhong",
                principalTable: "PhongBan",
                principalColumn: "MaPhong",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhanBo_ThanhVien_MaThanhVien",
                table: "PhanBo",
                column: "MaThanhVien",
                principalTable: "ThanhVien",
                principalColumn: "MaThanhVien",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhongBan_ThanhVien_TruongPhong",
                table: "PhongBan",
                column: "TruongPhong",
                principalTable: "ThanhVien",
                principalColumn: "MaThanhVien",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThanhVien_PhongBan_MaPhongBan",
                table: "ThanhVien");

            migrationBuilder.DropTable(
                name: "CanCuGiaiNgan");

            migrationBuilder.DropTable(
                name: "NhatKy");

            migrationBuilder.DropTable(
                name: "PhanBo");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "GiaiNgan");

            migrationBuilder.DropTable(
                name: "NghiemThu");

            migrationBuilder.DropTable(
                name: "KeHoachVon");

            migrationBuilder.DropTable(
                name: "HangMuc");

            migrationBuilder.DropTable(
                name: "HopDong");

            migrationBuilder.DropTable(
                name: "DuAn");

            migrationBuilder.DropTable(
                name: "NhaThau");

            migrationBuilder.DropTable(
                name: "ChuDauTu");

            migrationBuilder.DropTable(
                name: "PhongBan");

            migrationBuilder.DropTable(
                name: "ThanhVien");
        }
    }
}
