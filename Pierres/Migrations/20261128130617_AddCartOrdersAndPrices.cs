using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pierres.Migrations
{
    /// <inheritdoc />
    public partial class AddCartOrdersAndPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "PriceCents",
                table: "Treats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "BakeryOrders",
                columns: table => new
                {
                    BakeryOrderId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TotalCents = table.Column<long>(type: "INTEGER", nullable: false),
                    StripeSessionId = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakeryOrders", x => x.BakeryOrderId);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    TreatId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_CartItems_Treats_TreatId",
                        column: x => x.TreatId,
                        principalTable: "Treats",
                        principalColumn: "TreatId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakeryOrderItems",
                columns: table => new
                {
                    BakeryOrderItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BakeryOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    TreatName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    TreatId = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPriceCents = table.Column<long>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakeryOrderItems", x => x.BakeryOrderItemId);
                    table.ForeignKey(
                        name: "FK_BakeryOrderItems_BakeryOrders_BakeryOrderId",
                        column: x => x.BakeryOrderId,
                        principalTable: "BakeryOrders",
                        principalColumn: "BakeryOrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BakeryOrderItems_BakeryOrderId",
                table: "BakeryOrderItems",
                column: "BakeryOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_BakeryOrders_StripeSessionId",
                table: "BakeryOrders",
                column: "StripeSessionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_TreatId",
                table: "CartItems",
                column: "TreatId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId_TreatId",
                table: "CartItems",
                columns: new[] { "UserId", "TreatId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BakeryOrderItems");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "BakeryOrders");

            migrationBuilder.DropColumn(
                name: "PriceCents",
                table: "Treats");
        }
    }
}
