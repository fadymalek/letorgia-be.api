using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class convertinttostringusersal3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Critics_Prayers_PrayerId",
                table: "Critics");

            migrationBuilder.AlterColumn<int>(
                name: "PrayerId",
                table: "Critics",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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

            migrationBuilder.AlterColumn<int>(
                name: "PrayerId",
                table: "Critics",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Critics_Prayers_PrayerId",
                table: "Critics",
                column: "PrayerId",
                principalTable: "Prayers",
                principalColumn: "Id");
        }
    }
}
