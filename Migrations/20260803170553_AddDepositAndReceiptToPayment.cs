using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballFieldBooking_New.Migrations
{
    /// <inheritdoc />
    public partial class AddDepositAndReceiptToPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DepositAmount",
                table: "Payments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "DepositType",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptImageUrl",
                table: "Payments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepositAmount",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "DepositType",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ReceiptImageUrl",
                table: "Payments");
        }
    }
}
