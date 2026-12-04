using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.MySql.Migrations
{
    /// <inheritdoc />
    public partial class AddPathToImageData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "eshop.eshop_image_data",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Path",
                table: "eshop.eshop_image_data");
        }
    }
}
