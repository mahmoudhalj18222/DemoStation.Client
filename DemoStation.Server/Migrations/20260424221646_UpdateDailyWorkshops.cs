using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoStation.Server.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDailyWorkshops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManifestsCount",
                table: "DailyWorkshops");

            migrationBuilder.RenameColumn(
                name: "MealGivenTime",
                table: "DailyWorkshops",
                newName: "MorningMealTime");

            migrationBuilder.RenameColumn(
                name: "MealGivenBy",
                table: "DailyWorkshops",
                newName: "MorningMealGivenBy");

            migrationBuilder.RenameColumn(
                name: "MealGiven",
                table: "DailyWorkshops",
                newName: "MorningMealGiven");

            migrationBuilder.AddColumn<string>(
                name: "EveningBarcode",
                table: "DailyWorkshops",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EveningExpected",
                table: "DailyWorkshops",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EveningMealGiven",
                table: "DailyWorkshops",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EveningMealGivenBy",
                table: "DailyWorkshops",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EveningMealTime",
                table: "DailyWorkshops",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MorningBarcode",
                table: "DailyWorkshops",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EveningBarcode",
                table: "DailyWorkshops");

            migrationBuilder.DropColumn(
                name: "EveningExpected",
                table: "DailyWorkshops");

            migrationBuilder.DropColumn(
                name: "EveningMealGiven",
                table: "DailyWorkshops");

            migrationBuilder.DropColumn(
                name: "EveningMealGivenBy",
                table: "DailyWorkshops");

            migrationBuilder.DropColumn(
                name: "EveningMealTime",
                table: "DailyWorkshops");

            migrationBuilder.DropColumn(
                name: "MorningBarcode",
                table: "DailyWorkshops");

            migrationBuilder.RenameColumn(
                name: "MorningMealTime",
                table: "DailyWorkshops",
                newName: "MealGivenTime");

            migrationBuilder.RenameColumn(
                name: "MorningMealGivenBy",
                table: "DailyWorkshops",
                newName: "MealGivenBy");

            migrationBuilder.RenameColumn(
                name: "MorningMealGiven",
                table: "DailyWorkshops",
                newName: "MealGiven");

            migrationBuilder.AddColumn<int>(
                name: "ManifestsCount",
                table: "DailyWorkshops",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
