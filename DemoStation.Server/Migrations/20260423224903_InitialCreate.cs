using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoStation.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QRalbayan",
                table: "Manifests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DailyWorkshops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkshopId = table.Column<int>(type: "int", nullable: false),
                    WorkDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ManifestsCount = table.Column<int>(type: "int", nullable: false),
                    MealGiven = table.Column<bool>(type: "bit", nullable: false),
                    MealGivenTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MealGivenBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyWorkshops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyWorkshops_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Manifests_QRalbayan",
                table: "Manifests",
                column: "QRalbayan",
                unique: true,
                filter: "QRalbayan <> '' AND QRalbayan IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DailyWorkshops_WorkshopId_WorkDate",
                table: "DailyWorkshops",
                columns: new[] { "WorkshopId", "WorkDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyWorkshops");

            migrationBuilder.DropIndex(
                name: "IX_Manifests_QRalbayan",
                table: "Manifests");

            migrationBuilder.DropColumn(
                name: "QRalbayan",
                table: "Manifests");
        }
    }
}
