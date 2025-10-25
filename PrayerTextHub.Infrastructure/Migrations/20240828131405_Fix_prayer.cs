using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fix_prayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prayers_PrayBelongToId",
                table: "Prayers");

            migrationBuilder.DropIndex(
                name: "IX_Prayers_TuneId",
                table: "Prayers");

            migrationBuilder.DropIndex(
                name: "IX_Prayers_TypeId",
                table: "Prayers");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_PrayBelongToId",
                table: "Prayers",
                column: "PrayBelongToId");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_TuneId",
                table: "Prayers",
                column: "TuneId");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_TypeId",
                table: "Prayers",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prayers_PrayBelongToId",
                table: "Prayers");

            migrationBuilder.DropIndex(
                name: "IX_Prayers_TuneId",
                table: "Prayers");

            migrationBuilder.DropIndex(
                name: "IX_Prayers_TypeId",
                table: "Prayers");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_PrayBelongToId",
                table: "Prayers",
                column: "PrayBelongToId",
                unique: true,
                filter: "[PrayBelongToId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_TuneId",
                table: "Prayers",
                column: "TuneId",
                unique: true,
                filter: "[TuneId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Prayers_TypeId",
                table: "Prayers",
                column: "TypeId",
                unique: true,
                filter: "[TypeId] IS NOT NULL");
        }
    }
}
