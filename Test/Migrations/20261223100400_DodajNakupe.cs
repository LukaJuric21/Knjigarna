using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Test.Migrations;

public partial class DodajNakupe : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Nakupi",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UporabnikId = table.Column<string>(type: "TEXT", nullable: false),
                DatumNakupa = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Nakupi", x => x.Id);
                table.ForeignKey(
                    name: "FK_Nakupi_AspNetUsers_UporabnikId",
                    column: x => x.UporabnikId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PostavkeNakupa",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                NakupId = table.Column<int>(type: "INTEGER", nullable: false),
                KnjigaId = table.Column<int>(type: "INTEGER", nullable: false),
                Naslov = table.Column<string>(type: "TEXT", nullable: false),
                Avtor = table.Column<string>(type: "TEXT", nullable: false),
                Cena = table.Column<decimal>(type: "TEXT", nullable: false),
                Kolicina = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PostavkeNakupa", x => x.Id);
                table.ForeignKey(
                    name: "FK_PostavkeNakupa_Nakupi_NakupId",
                    column: x => x.NakupId,
                    principalTable: "Nakupi",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Nakupi_UporabnikId",
            table: "Nakupi",
            column: "UporabnikId");

        migrationBuilder.CreateIndex(
            name: "IX_PostavkeNakupa_NakupId",
            table: "PostavkeNakupa",
            column: "NakupId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "PostavkeNakupa");
        migrationBuilder.DropTable(name: "Nakupi");
    }
}
