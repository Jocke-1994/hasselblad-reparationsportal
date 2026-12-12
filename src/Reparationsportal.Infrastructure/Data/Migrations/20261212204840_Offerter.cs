using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reparationsportal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Offerter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offerter",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ArendeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Atgard = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    BeloppKr = table.Column<int>(type: "INTEGER", nullable: false),
                    BeraknadeDagar = table.Column<int>(type: "INTEGER", nullable: false),
                    Garanti = table.Column<bool>(type: "INTEGER", nullable: false),
                    Skickad = table.Column<long>(type: "INTEGER", nullable: false),
                    Svar = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Besvarad = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offerter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offerter_Arenden_ArendeId",
                        column: x => x.ArendeId,
                        principalTable: "Arenden",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offerter_ArendeId",
                table: "Offerter",
                column: "ArendeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Offerter");
        }
    }
}
