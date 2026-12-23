using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Test.Migrations;

public partial class DodajSeznamZelja : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Zelje",
            columns: table => new
            {
                UporabnikId = table.Column<string>(type: "TEXT", nullable: false),
                KnjigaId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Zelje", x => new { x.UporabnikId, x.KnjigaId });
                table.ForeignKey(
                    name: "FK_Zelje_AspNetUsers_UporabnikId",
                    column: x => x.UporabnikId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Zelje_Knjige_KnjigaId",
                    column: x => x.KnjigaId,
                    principalTable: "Knjige",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Zelje_KnjigaId",
            table: "Zelje",
            column: "KnjigaId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Zelje");
    }
}
