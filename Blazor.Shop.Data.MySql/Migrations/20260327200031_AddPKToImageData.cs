using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.MySql.Migrations
{
    /// <inheritdoc />
    public partial class AddPKToImageData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "eshop.eshop_image_data",
                newName: "eshop.eshop_image_data",
                newSchema: "eshop");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                schema: "eshop",
                table: "eshop.eshop_image_data",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_eshop_eshop_image_datum_id",
                schema: "eshop",
                table: "eshop.eshop_image_data",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_eshop_eshop_image_datum_id",
                schema: "eshop",
                table: "eshop.eshop_image_data");

            migrationBuilder.RenameTable(
                name: "eshop.eshop_image_data",
                schema: "eshop",
                newName: "eshop.eshop_image_data");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "eshop.eshop_image_data",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
        }
    }
}
