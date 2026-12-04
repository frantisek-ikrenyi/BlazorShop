using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.MySql
{
    /// <inheritdoc />
    public partial class AddPositionToProductTab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "EshopProductsProductTabs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "EshopProductsProductTabs");
        }
    }
}
