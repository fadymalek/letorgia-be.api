using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class text2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrayerId",
                table: "WordProperties",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WordProperties_PrayerId",
                table: "WordProperties",
                column: "PrayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_WordProperties_Prayers_PrayerId",
                table: "WordProperties",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WordProperties_Prayers_PrayerId",
                table: "WordProperties");

            migrationBuilder.DropIndex(
                name: "IX_WordProperties_PrayerId",
                table: "WordProperties");

            migrationBuilder.DropColumn(
                name: "PrayerId",
                table: "WordProperties");
        }
    }
}
