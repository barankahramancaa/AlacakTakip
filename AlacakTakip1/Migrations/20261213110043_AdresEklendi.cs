using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlacakTakip1.Migrations
{
    public partial class AdresEklendi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Musteriler",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Musteriler");
        }
    }
}
