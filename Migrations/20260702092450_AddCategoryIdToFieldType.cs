using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballFieldBooking_New.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryIdToFieldType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "FieldTypes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FieldTypes_CategoryId",
                table: "FieldTypes",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_FieldTypes_FieldCategories_CategoryId",
                table: "FieldTypes",
                column: "CategoryId",
                principalTable: "FieldCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FieldTypes_FieldCategories_CategoryId",
                table: "FieldTypes");

            migrationBuilder.DropIndex(
                name: "IX_FieldTypes_CategoryId",
                table: "FieldTypes");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "FieldTypes");
        }
    }
}
