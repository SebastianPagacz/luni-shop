using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuniShop.Module.Cart.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class cart52 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantitiy",
                schema: "cart",
                table: "ShoppingCartItems",
                newName: "Quantity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantity",
                schema: "cart",
                table: "ShoppingCartItems",
                newName: "Quantitiy");
        }
    }
}
