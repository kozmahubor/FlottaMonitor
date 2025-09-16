using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlottaMonitor.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gepjarmuvek",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Rendszam = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Tipus = table.Column<string>(type: "TEXT", nullable: false),
                    Allapot = table.Column<int>(type: "INTEGER", nullable: false),
                    BeszerzesDatuma = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UtolsoSzerviz = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Megjegyzes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gepjarmuvek", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gepjarmuvek");
        }
    }
}
