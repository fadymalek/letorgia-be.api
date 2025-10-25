using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class sourceprayerid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sources_Prayers_PrayerId",
                table: "Sources");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Sources");

            migrationBuilder.AlterColumn<int>(
                name: "PrayerId",
                table: "Sources",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sources_Prayers_PrayerId",
                table: "Sources",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sources_Prayers_PrayerId",
                table: "Sources");

            migrationBuilder.AlterColumn<int>(
                name: "PrayerId",
                table: "Sources",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Sources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Sources_Prayers_PrayerId",
                table: "Sources",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id");
        }
    }
}
