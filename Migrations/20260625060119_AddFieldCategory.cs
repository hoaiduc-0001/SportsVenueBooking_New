using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballFieldBooking_New.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "FootballFields",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "FieldCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldCategories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FootballFields_CategoryId",
                table: "FootballFields",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_FootballFields_FieldCategories_CategoryId",
                table: "FootballFields",
                column: "CategoryId",
                principalTable: "FieldCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FootballFields_FieldCategories_CategoryId",
                table: "FootballFields");

            migrationBuilder.DropTable(
                name: "FieldCategories");

            migrationBuilder.DropIndex(
                name: "IX_FootballFields_CategoryId",
                table: "FootballFields");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "FootballFields");
        }
    }
}
