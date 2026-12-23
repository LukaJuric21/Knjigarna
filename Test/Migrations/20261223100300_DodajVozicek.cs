using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Test.Migrations;

public partial class DodajVozicek : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PostavkeVozicka",
            columns: table => new
            {
                UporabnikId = table.Column<string>(type: "TEXT", nullable: false),
                KnjigaId = table.Column<int>(type: "INTEGER", nullable: false),
                Kolicina = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PostavkeVozicka", x => new { x.UporabnikId, x.KnjigaId });
                table.ForeignKey(
                    name: "FK_PostavkeVozicka_AspNetUsers_UporabnikId",
                    column: x => x.UporabnikId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PostavkeVozicka_Knjige_KnjigaId",
                    column: x => x.KnjigaId,
                    principalTable: "Knjige",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PostavkeVozicka_KnjigaId",
            table: "PostavkeVozicka",
            column: "KnjigaId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "PostavkeVozicka");
    }
}
