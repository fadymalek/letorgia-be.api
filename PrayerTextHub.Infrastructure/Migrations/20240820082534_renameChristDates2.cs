using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class renameChristDates2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_gregorianDates_Prayers_PrayerId",
                table: "gregorianDates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_gregorianDates",
                table: "gregorianDates");

            migrationBuilder.RenameTable(
                name: "gregorianDates",
                newName: "ChristDates");

            migrationBuilder.RenameIndex(
                name: "IX_gregorianDates_PrayerId",
                table: "ChristDates",
                newName: "IX_ChristDates_PrayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChristDates",
                table: "ChristDates",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChristDates_Prayers_PrayerId",
                table: "ChristDates",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChristDates_Prayers_PrayerId",
                table: "ChristDates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChristDates",
                table: "ChristDates");

            migrationBuilder.RenameTable(
                name: "ChristDates",
                newName: "gregorianDates");

            migrationBuilder.RenameIndex(
                name: "IX_ChristDates_PrayerId",
                table: "gregorianDates",
                newName: "IX_gregorianDates_PrayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_gregorianDates",
                table: "gregorianDates",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_gregorianDates_Prayers_PrayerId",
                table: "gregorianDates",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
