using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blazor.Shop.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddedRelatedProductsAndServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "id_stock_reservation",
                schema: "eshop",
                table: "eshop_stock_mvt",
                type: "bigint",
                nullable: true,
                defaultValueSql: "(NULL)");

            migrationBuilder.AddColumn<long>(
                name: "id_stock_transfer_receipt_detail",
                schema: "eshop",
                table: "eshop_stock_mvt",
                type: "bigint",
                nullable: true,
                defaultValueSql: "(NULL)");

            migrationBuilder.AddColumn<long>(
                name: "id_stock_transfer_shipment_detail",
                schema: "eshop",
                table: "eshop_stock_mvt",
                type: "bigint",
                nullable: true,
                defaultValueSql: "(NULL)");

            migrationBuilder.AddColumn<string>(
                name: "id_cart_line",
                schema: "eshop",
                table: "eshop_cart_product",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_svc_cart_line",
                schema: "eshop",
                table: "eshop_cart_product",
                columns: new[] { "id_cart", "id_cart_line" });

            migrationBuilder.CreateTable(
                name: "eshop_service_type",
                columns: table => new
                {
                    id_service_type = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_ty", x => x.id_service_type);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_transfer_history",
                columns: table => new
                {
                    id_stock_transfer_history = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer = table.Column<long>(type: "bigint", nullable: false),
                    id_stock_transfer_state = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_th", x => x.id_stock_transfer_history);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_transfer_receipt",
                columns: table => new
                {
                    id_stock_transfer_receipt = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer_shipment = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    date_received = table.Column<DateTime>(type: "datetime2", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_rc", x => x.id_stock_transfer_receipt);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_transfer_state",
                columns: table => new
                {
                    id_stock_transfer_state = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    color = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    editable = table.Column<bool>(type: "bit", nullable: false),
                    is_final = table.Column<bool>(type: "bit", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_ts", x => x.id_stock_transfer_state);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_transfer_state_lang",
                columns: table => new
                {
                    id_stock_transfer_state = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_tl", x => new { x.id_stock_transfer_state, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_store_warehouse",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false),
                    IdStoreWareHouse = table.Column<long>(type: "bigint", nullable: false),
                    is_default = table.Column<bool>(type: "bit", nullable: false),
                    allow_pickup = table.Column<bool>(type: "bit", nullable: false),
                    allow_shipping = table.Column<bool>(type: "bit", nullable: false),
                    allow_pos_sale = table.Column<bool>(type: "bit", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_sw", x => new { x.id_store, x.id_warehouse });
                });

            migrationBuilder.CreateTable(
                name: "EshopStockReservations",
                columns: table => new
                {
                    id_stock_reservation = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock = table.Column<long>(type: "bigint", nullable: false),
                    id_stock_transfer_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_order_detail = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    quantity_consumed = table.Column<int>(type: "int", nullable: false),
                    quantity_released = table.Column<int>(type: "int", nullable: false),
                    date_expiration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_rs", x => x.id_stock_reservation);
                });

            migrationBuilder.CreateTable(
                name: "EshopStockTransferDetails",
                columns: table => new
                {
                    id_stock_transfer_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    product_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ean13 = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    quantity_approved = table.Column<int>(type: "int", nullable: false),
                    quantity_cancelled = table.Column<int>(type: "int", nullable: false),
                    unit_cost = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_td", x => x.id_stock_transfer_detail);
                });

            migrationBuilder.CreateTable(
                name: "EshopStockTransferReceiptDetails",
                columns: table => new
                {
                    id_stock_transfer_receipt_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer_receipt = table.Column<long>(type: "bigint", nullable: false),
                    id_stock_transfer_shipment_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_stock = table.Column<long>(type: "bigint", nullable: false),
                    quantity_received = table.Column<int>(type: "int", nullable: false),
                    quantity_damaged = table.Column<int>(type: "int", nullable: false),
                    quantity_lost = table.Column<int>(type: "int", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_rd", x => x.id_stock_transfer_receipt_detail);
                });

            migrationBuilder.CreateTable(
                name: "EshopStockTransfers",
                columns: table => new
                {
                    id_stock_transfer = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    reference = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    id_warehouse_from = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse_to = table.Column<long>(type: "bigint", nullable: false),
                    id_stock_transfer_state = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    id_employee_approved = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    priority = table.Column<short>(type: "smallint", nullable: false),
                    date_expected = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_approved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_completed = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_cancelled = table.Column<DateTime>(type: "datetime2", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_tr", x => x.id_stock_transfer);
                });

            migrationBuilder.CreateTable(
                name: "EshopStockTransferShipmentDetails",
                columns: table => new
                {
                    id_stock_transfer_shipment_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer_shipment = table.Column<long>(type: "bigint", nullable: false),
                    id_stock_transfer_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_stock = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    unit_cost = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false),
                    batch_number = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    expiry_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_sd", x => x.id_stock_transfer_shipment_detail);
                });

            migrationBuilder.CreateTable(
                name: "EshopStockTransferShipments",
                columns: table => new
                {
                    id_stock_transfer_shipment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_stock_transfer = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    tracking_number = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    shipping_cost = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false),
                    date_dispatched = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_expected = table.Column<DateTime>(type: "datetime2", nullable: false),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_st_sh", x => x.id_stock_transfer_shipment);
                });

            migrationBuilder.CreateTable(
                name: "eshop_service_type_lang",
                columns: table => new
                {
                    id_service_type = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LangIdLang = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_tl", x => new { x.id_service_type, x.id_lang });
                    table.ForeignKey(
                        name: "FK_eshop_service_type_lang_eshop_lang_LangIdLang",
                        column: x => x.LangIdLang,
                        principalSchema: "eshop",
                        principalTable: "eshop_lang",
                        principalColumn: "id_lang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_svc_tl_0",
                        column: x => x.id_service_type,
                        principalTable: "eshop_service_type",
                        principalColumn: "id_service_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EshopProductServices",
                columns: table => new
                {
                    id_product_service = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_service_type = table.Column<long>(type: "bigint", nullable: false),
                    duration_months = table.Column<int>(type: "int", nullable: true),
                    pricing_type = table.Column<short>(type: "smallint", nullable: false),
                    percentage = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    allow_standalone = table.Column<bool>(type: "bit", nullable: false),
                    quantity_mode = table.Column<short>(type: "smallint", nullable: false),
                    requires_serial_number = table.Column<bool>(type: "bit", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_ps", x => x.id_product_service);
                    table.ForeignKey(
                        name: "fk_svc_ps_2",
                        column: x => x.id_service_type,
                        principalTable: "eshop_service_type",
                        principalColumn: "id_service_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_service_lang",
                columns: table => new
                {
                    id_product_service = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_short = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    terms = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eshop_product_service_lang", x => new { x.id_product_service, x.id_lang });
                    table.ForeignKey(
                        name: "fk_epsl_product_service",
                        column: x => x.id_product_service,
                        principalTable: "EshopProductServices",
                        principalColumn: "id_product_service",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_service_link",
                columns: table => new
                {
                    id_product_service_link = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_product_service = table.Column<long>(type: "bigint", nullable: false),
                    exclusive_group = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    required = table.Column<bool>(type: "bit", nullable: false),
                    recommended = table.Column<bool>(type: "bit", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_pl", x => x.id_product_service_link);
                    table.ForeignKey(
                        name: "fk_svc_pl_1",
                        column: x => x.id_product,
                        principalSchema: "eshop",
                        principalTable: "eshop_product",
                        principalColumn: "id_product",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_svc_pl_3",
                        column: x => x.id_product_service,
                        principalTable: "EshopProductServices",
                        principalColumn: "id_product_service",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EshopOrderDetailServices",
                columns: table => new
                {
                    id_order_detail_service = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_order_detail_parent = table.Column<long>(type: "bigint", nullable: false),
                    id_order_detail_service_line = table.Column<long>(type: "bigint", nullable: false),
                    id_product_service = table.Column<long>(type: "bigint", nullable: false),
                    duration_months = table.Column<int>(type: "int", nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    service_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    terms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_od", x => x.id_order_detail_service);
                    table.ForeignKey(
                        name: "fk_svc_od_1",
                        column: x => x.id_order_detail_parent,
                        principalSchema: "eshop",
                        principalTable: "eshop_order_detail",
                        principalColumn: "id_order_detail",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_svc_od_2",
                        column: x => x.id_order_detail_service_line,
                        principalSchema: "eshop",
                        principalTable: "eshop_order_detail",
                        principalColumn: "id_order_detail",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_svc_od_3",
                        column: x => x.id_product_service,
                        principalTable: "EshopProductServices",
                        principalColumn: "id_product_service",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EshopProductServiceShops",
                columns: table => new
                {
                    id_product_service = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    percentage = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    price = table.Column<decimal>(type: "decimal(10,6)", precision: 10, scale: 6, nullable: true),
                    minimum_product_price = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: true),
                    maximum_product_price = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: true),
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: false),
                    ShopIdShop = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_sh", x => new { x.id_product_service, x.id_shop });
                    table.ForeignKey(
                        name: "FK_EshopProductServiceShops_eshop_shop_ShopIdShop",
                        column: x => x.ShopIdShop,
                        principalSchema: "eshop",
                        principalTable: "eshop_shop",
                        principalColumn: "id_shop",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_svc_sh_0",
                        column: x => x.id_product_service,
                        principalTable: "EshopProductServices",
                        principalColumn: "id_product_service",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_product_service",
                columns: table => new
                {
                    id_cart_product_service = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_cart = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    id_parent_cart_line = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    unit_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false, defaultValue: 0m),
                    unit_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false, defaultValue: 0m),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    id_product_service_link = table.Column<long>(type: "bigint", nullable: false),
                    ParentLineIdCart = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParentLineIdProduct = table.Column<long>(type: "bigint", nullable: false),
                    ParentLineIdProductAttribute = table.Column<long>(type: "bigint", nullable: false),
                    ParentLineIdCustomization = table.Column<long>(type: "bigint", nullable: false),
                    ParentLineIdAddressDelivery = table.Column<long>(type: "bigint", nullable: false),
                    EshopProductServiceLinkIdProductServiceLink = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eshop_cart_product_service", x => x.id_cart_product_service);
                    table.ForeignKey(
                        name: "FK_eshop_cart_product_service_eshop_cart_product_ParentLineIdCart_ParentLineIdProduct_ParentLineIdProductAttribute_ParentLineId~",
                        columns: x => new { x.ParentLineIdCart, x.ParentLineIdProduct, x.ParentLineIdProductAttribute, x.ParentLineIdCustomization, x.ParentLineIdAddressDelivery },
                        principalSchema: "eshop",
                        principalTable: "eshop_cart_product",
                        principalColumns: new[] { "id_cart", "id_product", "id_product_attribute", "id_customization", "id_address_delivery" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_eshop_cart_product_service_eshop_product_service_link_EshopProductServiceLinkIdProductServiceLink",
                        column: x => x.EshopProductServiceLinkIdProductServiceLink,
                        principalTable: "eshop_product_service_link",
                        principalColumn: "id_product_service_link");
                    table.ForeignKey(
                        name: "fk_ecps_service_link",
                        column: x => x.id_product_service_link,
                        principalTable: "eshop_product_service_link",
                        principalColumn: "id_product_service_link",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_detail_service_tax",
                columns: table => new
                {
                    id_order_detail_service = table.Column<long>(type: "bigint", nullable: false),
                    id_tax = table.Column<long>(type: "bigint", nullable: false),
                    rate = table.Column<decimal>(type: "decimal(10,4)", precision: 10, scale: 4, nullable: false, defaultValue: 0m),
                    taxable_amount = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false, defaultValue: 0m),
                    unit_amount = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false, defaultValue: 0m),
                    total_amount = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false, defaultValue: 0m),
                    position = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_eshop_order_detail_service_tax", x => new { x.id_order_detail_service, x.id_tax });
                    table.ForeignKey(
                        name: "fk_eodst_order_detail_service",
                        column: x => x.id_order_detail_service,
                        principalTable: "EshopOrderDetailServices",
                        principalColumn: "id_order_detail_service",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_eodst_tax",
                        column: x => x.id_tax,
                        principalSchema: "eshop",
                        principalTable: "eshop_tax",
                        principalColumn: "id_tax",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EshopProductWarranties",
                columns: table => new
                {
                    id_product_warranty = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_order_detail_service = table.Column<long>(type: "bigint", nullable: true),
                    id_order_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    serial_number = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    warranty_number = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    warranty_type = table.Column<short>(type: "smallint", nullable: false),
                    date_start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_end = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_pw", x => x.id_product_warranty);
                    table.ForeignKey(
                        name: "fk_svc_pw_1",
                        column: x => x.id_order_detail_service,
                        principalTable: "EshopOrderDetailServices",
                        principalColumn: "id_order_detail_service",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_svc_pw_2",
                        column: x => x.id_order_detail,
                        principalSchema: "eshop",
                        principalTable: "eshop_order_detail",
                        principalColumn: "id_order_detail",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_svc_pw_3",
                        column: x => x.id_customer,
                        principalSchema: "eshop",
                        principalTable: "eshop_customer",
                        principalColumn: "id_customer",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_service_price_range",
                columns: table => new
                {
                    id_product_service_price_range = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_product_service = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    price_from = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false),
                    price_to = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: true),
                    service_price = table.Column<decimal>(type: "decimal(20,6)", precision: 20, scale: 6, nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductServiceShopIdProductService = table.Column<long>(type: "bigint", nullable: false),
                    ProductServiceShopIdShop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_service_price_range", x => x.id_product_service_price_range);
                    table.ForeignKey(
                        name: "FK_eshop_product_service_price_range_EshopProductServiceShops_ProductServiceShopIdProductService_ProductServiceShopIdShop",
                        columns: x => new { x.ProductServiceShopIdProductService, x.ProductServiceShopIdShop },
                        principalTable: "EshopProductServiceShops",
                        principalColumns: new[] { "id_product_service", "id_shop" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_price_range_currency",
                        column: x => x.id_currency,
                        principalSchema: "eshop",
                        principalTable: "eshop_currency",
                        principalColumn: "id_currency",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EshopWarrantyClaims",
                columns: table => new
                {
                    id_warranty_claim = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_product_warranty = table.Column<long>(type: "bigint", nullable: false),
                    claim_number = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    resolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date_submitted = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_resolved = table.Column<DateTime>(type: "datetime2", nullable: true),
                    date_add = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_svc_wc", x => x.id_warranty_claim);
                    table.ForeignKey(
                        name: "fk_svc_wc_1",
                        column: x => x.id_product_warranty,
                        principalTable: "EshopProductWarranties",
                        principalColumn: "id_product_warranty",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "eshop_stock_transfer_state",
                columns: new[] { "id_stock_transfer_state", "active", "code", "color", "editable", "is_final", "position" },
                values: new object[,]
                {
                    { 1L, true, "DRAFT", "#9E9E9E", true, false, 1 },
                    { 2L, true, "PENDING_APPROVAL", "#FF9800", false, false, 2 },
                    { 3L, true, "APPROVED", "#2196F3", false, false, 3 },
                    { 4L, true, "RESERVED", "#3F51B5", false, false, 4 },
                    { 5L, true, "PARTIALLY_DISPATCHED", "#673AB7", false, false, 5 },
                    { 6L, true, "IN_TRANSIT", "#9C27B0", false, false, 6 },
                    { 7L, true, "PARTIALLY_RECEIVED", "#009688", false, false, 7 },
                    { 8L, true, "RECEIVED", "#4CAF50", false, false, 8 },
                    { 9L, true, "COMPLETED", "#2E7D32", false, true, 9 },
                    { 10L, true, "CANCELLED", "#F44336", false, true, 10 },
                    { 11L, true, "REJECTED", "#D32F2F", false, true, 11 },
                    { 12L, true, "DISCREPANCY", "#FF5722", false, false, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_ecps_cart",
                table: "eshop_cart_product_service",
                column: "id_cart");

            migrationBuilder.CreateIndex(
                name: "ix_ecps_parent_line",
                table: "eshop_cart_product_service",
                column: "id_parent_cart_line");

            migrationBuilder.CreateIndex(
                name: "IX_eshop_cart_product_service_EshopProductServiceLinkIdProductServiceLink",
                table: "eshop_cart_product_service",
                column: "EshopProductServiceLinkIdProductServiceLink");

            migrationBuilder.CreateIndex(
                name: "IX_eshop_cart_product_service_id_product_service_link",
                table: "eshop_cart_product_service",
                column: "id_product_service_link");

            migrationBuilder.CreateIndex(
                name: "IX_eshop_cart_product_service_ParentLineIdCart_ParentLineIdProduct_ParentLineIdProductAttribute_ParentLineIdCustomization_Paren~",
                table: "eshop_cart_product_service",
                columns: new[] { "ParentLineIdCart", "ParentLineIdProduct", "ParentLineIdProductAttribute", "ParentLineIdCustomization", "ParentLineIdAddressDelivery" });

            migrationBuilder.CreateIndex(
                name: "ix_eodst_tax",
                table: "eshop_order_detail_service_tax",
                column: "id_tax");

            migrationBuilder.CreateIndex(
                name: "ix_epsl_lang",
                table: "eshop_product_service_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "ix_svc_pl_1",
                table: "eshop_product_service_link",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "ix_svc_pl_3",
                table: "eshop_product_service_link",
                column: "id_product_service");

            migrationBuilder.CreateIndex(
                name: "ux_svc_offer",
                table: "eshop_product_service_link",
                columns: new[] { "id_product", "id_product_attribute", "id_product_service" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_eshop_product_service_price_range_id_currency",
                table: "eshop_product_service_price_range",
                column: "id_currency");

            migrationBuilder.CreateIndex(
                name: "IX_eshop_product_service_price_range_ProductServiceShopIdProductService_ProductServiceShopIdShop",
                table: "eshop_product_service_price_range",
                columns: new[] { "ProductServiceShopIdProductService", "ProductServiceShopIdShop" });

            migrationBuilder.CreateIndex(
                name: "ux_service_price_range",
                table: "eshop_product_service_price_range",
                columns: new[] { "id_product_service", "id_shop", "id_currency", "price_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_svc_ty",
                table: "eshop_service_type",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_eshop_service_type_lang_LangIdLang",
                table: "eshop_service_type_lang",
                column: "LangIdLang");

            migrationBuilder.CreateIndex(
                name: "ix_svc_tl_1",
                table: "eshop_service_type_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "ix_st_th_1",
                table: "eshop_stock_transfer_history",
                column: "id_stock_transfer");

            migrationBuilder.CreateIndex(
                name: "ix_st_th_2",
                table: "eshop_stock_transfer_history",
                column: "id_stock_transfer_state");

            migrationBuilder.CreateIndex(
                name: "ix_st_th_3",
                table: "eshop_stock_transfer_history",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "ix_st_rc_1",
                table: "eshop_stock_transfer_receipt",
                column: "id_stock_transfer_shipment");

            migrationBuilder.CreateIndex(
                name: "ix_st_rc_3",
                table: "eshop_stock_transfer_receipt",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "ux_st_rc",
                table: "eshop_stock_transfer_receipt",
                column: "reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_st_ts",
                table: "eshop_stock_transfer_state",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_st_tl_1",
                table: "eshop_stock_transfer_state_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "ux_st_sw",
                table: "eshop_store_warehouse",
                column: "id_warehouse",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_svc_od_1",
                table: "EshopOrderDetailServices",
                column: "id_order_detail_parent");

            migrationBuilder.CreateIndex(
                name: "ix_svc_od_3",
                table: "EshopOrderDetailServices",
                column: "id_product_service");

            migrationBuilder.CreateIndex(
                name: "ux_svc_od",
                table: "EshopOrderDetailServices",
                column: "id_order_detail_service_line",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_svc_ps_2",
                table: "EshopProductServices",
                column: "id_service_type");

            migrationBuilder.CreateIndex(
                name: "IX_EshopProductServiceShops_ShopIdShop",
                table: "EshopProductServiceShops",
                column: "ShopIdShop");

            migrationBuilder.CreateIndex(
                name: "ix_svc_sh_1",
                table: "EshopProductServiceShops",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "ix_svc_pw_1",
                table: "EshopProductWarranties",
                column: "id_order_detail_service");

            migrationBuilder.CreateIndex(
                name: "ix_svc_pw_2",
                table: "EshopProductWarranties",
                column: "id_order_detail");

            migrationBuilder.CreateIndex(
                name: "ix_svc_pw_3",
                table: "EshopProductWarranties",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "ux_svc_pw",
                table: "EshopProductWarranties",
                column: "warranty_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_st_rs_1",
                table: "EshopStockReservations",
                column: "id_stock");

            migrationBuilder.CreateIndex(
                name: "ix_st_rs_2",
                table: "EshopStockReservations",
                column: "id_stock_transfer_detail");

            migrationBuilder.CreateIndex(
                name: "ix_st_rs_3",
                table: "EshopStockReservations",
                column: "id_order_detail");

            migrationBuilder.CreateIndex(
                name: "ix_st_td_1",
                table: "EshopStockTransferDetails",
                column: "id_stock_transfer");

            migrationBuilder.CreateIndex(
                name: "ix_st_td_2",
                table: "EshopStockTransferDetails",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "ix_st_rd_1",
                table: "EshopStockTransferReceiptDetails",
                column: "id_stock_transfer_receipt");

            migrationBuilder.CreateIndex(
                name: "ix_st_rd_2",
                table: "EshopStockTransferReceiptDetails",
                column: "id_stock_transfer_shipment_detail");

            migrationBuilder.CreateIndex(
                name: "ix_st_rd_3",
                table: "EshopStockTransferReceiptDetails",
                column: "id_stock");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_1",
                table: "EshopStockTransfers",
                column: "id_warehouse_from");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_2",
                table: "EshopStockTransfers",
                column: "id_warehouse_to");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_3",
                table: "EshopStockTransfers",
                column: "id_stock_transfer_state");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_4",
                table: "EshopStockTransfers",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_5",
                table: "EshopStockTransfers",
                column: "id_employee_approved");

            migrationBuilder.CreateIndex(
                name: "ix_st_tr_6",
                table: "EshopStockTransfers",
                column: "id_currency");

            migrationBuilder.CreateIndex(
                name: "ux_st_tr",
                table: "EshopStockTransfers",
                column: "reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_st_sd_1",
                table: "EshopStockTransferShipmentDetails",
                column: "id_stock_transfer_shipment");

            migrationBuilder.CreateIndex(
                name: "ix_st_sd_2",
                table: "EshopStockTransferShipmentDetails",
                column: "id_stock_transfer_detail");

            migrationBuilder.CreateIndex(
                name: "ix_st_sd_3",
                table: "EshopStockTransferShipmentDetails",
                column: "id_stock");

            migrationBuilder.CreateIndex(
                name: "ix_st_sh_1",
                table: "EshopStockTransferShipments",
                column: "id_stock_transfer");

            migrationBuilder.CreateIndex(
                name: "ix_st_sh_3",
                table: "EshopStockTransferShipments",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "ix_st_sh_4",
                table: "EshopStockTransferShipments",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "ux_st_sh",
                table: "EshopStockTransferShipments",
                column: "reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_svc_wc_1",
                table: "EshopWarrantyClaims",
                column: "id_product_warranty");

            migrationBuilder.CreateIndex(
                name: "ux_svc_wc",
                table: "EshopWarrantyClaims",
                column: "claim_number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "eshop_cart_product_service");

            migrationBuilder.DropTable(
                name: "eshop_order_detail_service_tax");

            migrationBuilder.DropTable(
                name: "eshop_product_service_lang");

            migrationBuilder.DropTable(
                name: "eshop_product_service_price_range");

            migrationBuilder.DropTable(
                name: "eshop_service_type_lang");

            migrationBuilder.DropTable(
                name: "eshop_stock_transfer_history");

            migrationBuilder.DropTable(
                name: "eshop_stock_transfer_receipt");

            migrationBuilder.DropTable(
                name: "eshop_stock_transfer_state");

            migrationBuilder.DropTable(
                name: "eshop_stock_transfer_state_lang");

            migrationBuilder.DropTable(
                name: "eshop_store_warehouse");

            migrationBuilder.DropTable(
                name: "EshopStockReservations");

            migrationBuilder.DropTable(
                name: "EshopStockTransferDetails");

            migrationBuilder.DropTable(
                name: "EshopStockTransferReceiptDetails");

            migrationBuilder.DropTable(
                name: "EshopStockTransfers");

            migrationBuilder.DropTable(
                name: "EshopStockTransferShipmentDetails");

            migrationBuilder.DropTable(
                name: "EshopStockTransferShipments");

            migrationBuilder.DropTable(
                name: "EshopWarrantyClaims");

            migrationBuilder.DropTable(
                name: "eshop_product_service_link");

            migrationBuilder.DropTable(
                name: "EshopProductServiceShops");

            migrationBuilder.DropTable(
                name: "EshopProductWarranties");

            migrationBuilder.DropTable(
                name: "EshopOrderDetailServices");

            migrationBuilder.DropTable(
                name: "EshopProductServices");

            migrationBuilder.DropTable(
                name: "eshop_service_type");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_svc_cart_line",
                schema: "eshop",
                table: "eshop_cart_product");

            migrationBuilder.DropColumn(
                name: "id_stock_reservation",
                schema: "eshop",
                table: "eshop_stock_mvt");

            migrationBuilder.DropColumn(
                name: "id_stock_transfer_receipt_detail",
                schema: "eshop",
                table: "eshop_stock_mvt");

            migrationBuilder.DropColumn(
                name: "id_stock_transfer_shipment_detail",
                schema: "eshop",
                table: "eshop_stock_mvt");

            migrationBuilder.DropColumn(
                name: "id_cart_line",
                schema: "eshop",
                table: "eshop_cart_product");
        }
    }
}
