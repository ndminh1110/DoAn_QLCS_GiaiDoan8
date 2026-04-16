using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLCS.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoCSDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaSi",
                columns: table => new
                {
                    CaSiId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenCS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgSinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CatXe = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaSi", x => x.CaSiId);
                });

            migrationBuilder.CreateTable(
                name: "Show",
                columns: table => new
                {
                    ShowId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenShow = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgDien = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GiaVe = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Show", x => x.ShowId);
                });

            migrationBuilder.CreateTable(
                name: "TacGia",
                columns: table => new
                {
                    TacGiaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenTG = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgSinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DChi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TacGia", x => x.TacGiaId);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    TaiKhoanId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.TaiKhoanId);
                });

            migrationBuilder.CreateTable(
                name: "Album",
                columns: table => new
                {
                    AlbumId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenAlbum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CSId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgPhatHanh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaSiId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Album", x => x.AlbumId);
                    table.ForeignKey(
                        name: "FK_Album_CaSi_CaSiId",
                        column: x => x.CaSiId,
                        principalTable: "CaSi",
                        principalColumn: "CaSiId");
                });

            migrationBuilder.CreateTable(
                name: "ShowCaSi",
                columns: table => new
                {
                    ShowId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CaSiId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CatXe = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShowCaSi", x => new { x.ShowId, x.CaSiId });
                    table.ForeignKey(
                        name: "FK_ShowCaSi_CaSi_CaSiId",
                        column: x => x.CaSiId,
                        principalTable: "CaSi",
                        principalColumn: "CaSiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShowCaSi_Show_ShowId",
                        column: x => x.ShowId,
                        principalTable: "Show",
                        principalColumn: "ShowId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Single",
                columns: table => new
                {
                    BaiHatId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenBH = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaSiId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TacGiaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgPhatHanh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaSiHoTroId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Single", x => x.BaiHatId);
                    table.ForeignKey(
                        name: "FK_Single_CaSi_CaSiHoTroId",
                        column: x => x.CaSiHoTroId,
                        principalTable: "CaSi",
                        principalColumn: "CaSiId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Single_CaSi_CaSiId",
                        column: x => x.CaSiId,
                        principalTable: "CaSi",
                        principalColumn: "CaSiId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Single_TacGia_TacGiaId",
                        column: x => x.TacGiaId,
                        principalTable: "TacGia",
                        principalColumn: "TacGiaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlbumSingle",
                columns: table => new
                {
                    AlbumId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BaiHatId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlbumSingle", x => new { x.AlbumId, x.BaiHatId });
                    table.ForeignKey(
                        name: "FK_AlbumSingle_Album_AlbumId",
                        column: x => x.AlbumId,
                        principalTable: "Album",
                        principalColumn: "AlbumId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlbumSingle_Single_BaiHatId",
                        column: x => x.BaiHatId,
                        principalTable: "Single",
                        principalColumn: "BaiHatId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Album_CaSiId",
                table: "Album",
                column: "CaSiId");

            migrationBuilder.CreateIndex(
                name: "IX_AlbumSingle_BaiHatId",
                table: "AlbumSingle",
                column: "BaiHatId");

            migrationBuilder.CreateIndex(
                name: "IX_ShowCaSi_CaSiId",
                table: "ShowCaSi",
                column: "CaSiId");

            migrationBuilder.CreateIndex(
                name: "IX_Single_CaSiHoTroId",
                table: "Single",
                column: "CaSiHoTroId");

            migrationBuilder.CreateIndex(
                name: "IX_Single_CaSiId",
                table: "Single",
                column: "CaSiId");

            migrationBuilder.CreateIndex(
                name: "IX_Single_TacGiaId",
                table: "Single",
                column: "TacGiaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlbumSingle");

            migrationBuilder.DropTable(
                name: "ShowCaSi");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "Album");

            migrationBuilder.DropTable(
                name: "Single");

            migrationBuilder.DropTable(
                name: "Show");

            migrationBuilder.DropTable(
                name: "CaSi");

            migrationBuilder.DropTable(
                name: "TacGia");
        }
    }
}
