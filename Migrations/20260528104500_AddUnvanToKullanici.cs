using DersMatik.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DersMatik.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260528104500_AddUnvanToKullanici")]
    public partial class AddUnvanToKullanici : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Unvan",
                table: "Kullanicilar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Unvan",
                table: "Kullanicilar");
        }
    }
}
