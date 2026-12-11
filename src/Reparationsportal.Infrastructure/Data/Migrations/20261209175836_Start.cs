using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reparationsportal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Start : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Verkstader",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Namn = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ArPartner = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verkstader", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Verkstader",
                columns: new[] { "Id", "ArPartner", "Namn" },
                values: new object[,]
                {
                    { new Guid("8f2b6c1e-0000-4000-8000-000000000001"), false, "Göteborg" },
                    { new Guid("8f2b6c1e-0000-4000-8000-000000000002"), true, "Partner Stockholm" },
                    { new Guid("8f2b6c1e-0000-4000-8000-000000000003"), true, "Partner Malmö" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Verkstader_Namn",
                table: "Verkstader",
                column: "Namn",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Verkstader");
        }
    }
}
