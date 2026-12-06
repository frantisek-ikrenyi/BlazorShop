using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class GuestUniqueIdAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GuestUniqueId",
                schema: "eshop",
                table: "eshop_guest",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuestUniqueId",
                schema: "eshop",
                table: "eshop_guest");
        }
    }
}
