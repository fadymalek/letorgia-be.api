using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class prayerNames1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrayerName_Prayers_PrayerId",
                table: "PrayerName");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrayerName",
                table: "PrayerName");

            migrationBuilder.RenameTable(
                name: "PrayerName",
                newName: "prayerNames");

            migrationBuilder.RenameIndex(
                name: "IX_PrayerName_PrayerId",
                table: "prayerNames",
                newName: "IX_prayerNames_PrayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_prayerNames",
                table: "prayerNames",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_prayerNames_Prayers_PrayerId",
                table: "prayerNames",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_prayerNames_Prayers_PrayerId",
                table: "prayerNames");

            migrationBuilder.DropPrimaryKey(
                name: "PK_prayerNames",
                table: "prayerNames");

            migrationBuilder.RenameTable(
                name: "prayerNames",
                newName: "PrayerName");

            migrationBuilder.RenameIndex(
                name: "IX_prayerNames_PrayerId",
                table: "PrayerName",
                newName: "IX_PrayerName_PrayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrayerName",
                table: "PrayerName",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrayerName_Prayers_PrayerId",
                table: "PrayerName",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
