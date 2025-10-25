using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class text : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WordProperties_TextId",
                table: "WordProperties");

            migrationBuilder.CreateIndex(
                name: "IX_WordProperties_TextId",
                table: "WordProperties",
                column: "TextId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WordProperties_TextId",
                table: "WordProperties");

            migrationBuilder.CreateIndex(
                name: "IX_WordProperties_TextId",
                table: "WordProperties",
                column: "TextId",
                unique: true);
        }
    }
}
