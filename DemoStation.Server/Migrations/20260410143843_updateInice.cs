using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoStation.Server.Migrations
{
    /// <inheritdoc />
    public partial class updateInice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. أضف العمود بحيث يقبل NULL أولاً
            migrationBuilder.AddColumn<int>(
                name: "PriceFuelID",
                table: "Invoices",
                type: "int",
                nullable: true);  // تغيير إلى true مؤقتاً

            // 2. حدّث البيانات الموجودة بقيمة صحيحة (مثلاً أول Id موجود في priceFules)
            migrationBuilder.Sql(
                "UPDATE Invoices SET PriceFuelID = (SELECT TOP 1 Id FROM priceFules)");

            // 3. الآن غيّر العمود إلى NOT NULL
            migrationBuilder.Sql(
                "ALTER TABLE Invoices ALTER COLUMN PriceFuelID int NOT NULL");

            // 4. أضف الـ Foreign Key
            migrationBuilder.CreateIndex(
                name: "IX_Invoices_PriceFuelID",
                table: "Invoices",
                column: "PriceFuelID");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_priceFules_PriceFuelID",
                table: "Invoices",
                column: "PriceFuelID",
                principalTable: "priceFules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_priceFules_PriceFuelID",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_PriceFuelID",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "PriceFuelID",
                table: "Invoices");

            migrationBuilder.AddColumn<string>(
                name: "type_fule",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
