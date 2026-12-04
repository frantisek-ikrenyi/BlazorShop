using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.MySql
{
    /// <inheritdoc />
    public partial class AddUniqueIdImageDataTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UniqueId",
                schema: "eshop",
                table: "eshop.eshop_image_data",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UniqueId",
                schema: "eshop",
                table: "eshop.eshop_image_data");
        }
    }
}
