using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrayerTextHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class prayerNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Prayers");

            migrationBuilder.CreateTable(
                name: "PrayerName",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrayerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrayerName", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrayerName_Prayers_PrayerId",
                        column: x => x.PrayerId,
                        principalTable: "Prayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrayerName_PrayerId",
                table: "PrayerName",
                column: "PrayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrayerName");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Prayers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
