using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class criticize2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrayerId",
                table: "Critics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Critics_PrayerId",
                table: "Critics",
                column: "PrayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Critics_Prayers_PrayerId",
                table: "Critics",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Critics_Prayers_PrayerId",
                table: "Critics");

            migrationBuilder.DropIndex(
                name: "IX_Critics_PrayerId",
                table: "Critics");

            migrationBuilder.DropColumn(
                name: "PrayerId",
                table: "Critics");
        }
    }
}
