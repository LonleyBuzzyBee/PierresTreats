using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pierres.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStripeCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BakeryOrders_StripeSessionId",
                table: "BakeryOrders");

            migrationBuilder.DropColumn(
                name: "StripeSessionId",
                table: "BakeryOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StripeSessionId",
                table: "BakeryOrders",
                type: "TEXT",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BakeryOrders_StripeSessionId",
                table: "BakeryOrders",
                column: "StripeSessionId",
                unique: true);
        }
    }
}
