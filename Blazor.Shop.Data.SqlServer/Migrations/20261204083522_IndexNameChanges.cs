using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class IndexNameChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_tax_rule",
                newName: "id_tax_eshop_tax_rule");

            migrationBuilder.RenameIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_order_invoice_tax",
                newName: "id_tax_eshop_order_invoice_tax");

            migrationBuilder.RenameIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_order_detail_tax",
                newName: "id_tax_eshop_order_detail_tax");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "id_tax_eshop_tax_rule",
                schema: "eshop",
                table: "eshop_tax_rule",
                newName: "id_tax");

            migrationBuilder.RenameIndex(
                name: "id_tax_eshop_order_invoice_tax",
                schema: "eshop",
                table: "eshop_order_invoice_tax",
                newName: "id_tax");

            migrationBuilder.RenameIndex(
                name: "id_tax_eshop_order_detail_tax",
                schema: "eshop",
                table: "eshop_order_detail_tax",
                newName: "id_tax");
        }
    }
}
