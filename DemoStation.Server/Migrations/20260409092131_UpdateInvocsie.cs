using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoStation.Server.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInvocsie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "amount_fule",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "number_counter",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "type_fule",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "amount_fule",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "number_counter",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "type_fule",
                table: "Invoices");
        }
    }
}
