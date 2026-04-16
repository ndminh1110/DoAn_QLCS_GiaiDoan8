using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLCS.Migrations
{
    /// <inheritdoc />
    public partial class XoaCotCatXe_ShowCasi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CatXe",
                table: "ShowCaSi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CatXe",
                table: "ShowCaSi",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
