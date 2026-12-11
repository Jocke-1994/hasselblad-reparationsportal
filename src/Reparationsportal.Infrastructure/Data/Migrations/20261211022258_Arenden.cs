using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reparationsportal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Arenden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Adress",
                table: "Verkstader",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Arenden",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Lopnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Ar = table.Column<int>(type: "INTEGER", nullable: false),
                    KundId = table.Column<Guid>(type: "TEXT", nullable: false),
                    VerkstadId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Modell = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Serienummer = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Felbeskrivning = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    Garanti = table.Column<bool>(type: "INTEGER", nullable: false),
                    Inkopsdatum = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Skapad = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arenden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Arenden_AspNetUsers_KundId",
                        column: x => x.KundId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Arenden_Verkstader_VerkstadId",
                        column: x => x.VerkstadId,
                        principalTable: "Verkstader",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Statushandelser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ArendeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Kommentar = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    AndradAv = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tid = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statushandelser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Statushandelser_Arenden_ArendeId",
                        column: x => x.ArendeId,
                        principalTable: "Arenden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Statushandelser_AspNetUsers_AndradAv",
                        column: x => x.AndradAv,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Verkstader",
                keyColumn: "Id",
                keyValue: new Guid("8f2b6c1e-0000-4000-8000-000000000001"),
                column: "Adress",
                value: "Serviceverkstaden, Box 000, 400 00 Göteborg");

            migrationBuilder.UpdateData(
                table: "Verkstader",
                keyColumn: "Id",
                keyValue: new Guid("8f2b6c1e-0000-4000-8000-000000000002"),
                column: "Adress",
                value: "Partner Stockholm, Box 000, 100 00 Stockholm");

            migrationBuilder.UpdateData(
                table: "Verkstader",
                keyColumn: "Id",
                keyValue: new Guid("8f2b6c1e-0000-4000-8000-000000000003"),
                column: "Adress",
                value: "Partner Malmö, Box 000, 200 00 Malmö");

            migrationBuilder.CreateIndex(
                name: "IX_Arenden_Ar_Lopnummer",
                table: "Arenden",
                columns: new[] { "Ar", "Lopnummer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Arenden_KundId",
                table: "Arenden",
                column: "KundId");

            migrationBuilder.CreateIndex(
                name: "IX_Arenden_VerkstadId",
                table: "Arenden",
                column: "VerkstadId");

            migrationBuilder.CreateIndex(
                name: "IX_Statushandelser_AndradAv",
                table: "Statushandelser",
                column: "AndradAv");

            migrationBuilder.CreateIndex(
                name: "IX_Statushandelser_ArendeId",
                table: "Statushandelser",
                column: "ArendeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Statushandelser");

            migrationBuilder.DropTable(
                name: "Arenden");

            migrationBuilder.DropColumn(
                name: "Adress",
                table: "Verkstader");
        }
    }
}
