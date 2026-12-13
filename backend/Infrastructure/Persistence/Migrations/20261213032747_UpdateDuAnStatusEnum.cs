using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QldaApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDuAnStatusEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DuAn_TrangThai",
                table: "DuAn");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DuAn_TrangThai",
                table: "DuAn",
                sql: "TrangThai IN ('ChuanBi','DeXuat','LapKeHoach','PheDuyet','DangThucHien','TamDung','HoanThanh','DongDuAn')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_DuAn_TrangThai",
                table: "DuAn");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DuAn_TrangThai",
                table: "DuAn",
                sql: "TrangThai IN ('ChuanBi','LapKeHoach','PheDuyet','DangThucHien','TamDung','HoanThanh','QuyetToan','DongDuAn')");
        }
    }
}
