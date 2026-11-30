using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pierres.Migrations
{
    /// <inheritdoc />
    public partial class AddTreatImageAndIngredients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Treats",
                type: "TEXT",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ingredients",
                table: "Treats",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Treats");

            migrationBuilder.DropColumn(
                name: "Ingredients",
                table: "Treats");
        }
    }
}
