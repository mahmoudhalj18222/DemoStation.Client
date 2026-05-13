using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoStation.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceFuel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "priceFules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeFule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PricePerLiter = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_priceFules", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "priceFules");
        }
    }
}
