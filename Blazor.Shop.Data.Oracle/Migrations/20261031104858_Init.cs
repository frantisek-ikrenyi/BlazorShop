using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.Oracle.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ESHOP");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    UserName = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    PasswordHash = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "eshop_access",
                schema: "ESHOP",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_authorization_role = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_access_id_profile", x => new { x.id_profile, x.id_authorization_role });
                });

            migrationBuilder.CreateTable(
                name: "eshop_accessory",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_1 = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_2 = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_accessory_id_product_1", x => new { x.id_product_1, x.id_product_2 });
                });

            migrationBuilder.CreateTable(
                name: "eshop_address",
                schema: "ESHOP",
                columns: table => new
                {
                    id_address = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_state = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_manufacturer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    alias = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    company = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    address1 = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    address2 = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)"),
                    postcode = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    city = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    other = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    phone = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    phone_mobile = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    vat_number = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    dni = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_address_id_address", x => x.id_address);
                });

            migrationBuilder.CreateTable(
                name: "eshop_address_format",
                schema: "ESHOP",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    format = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_address_format_id_country", x => x.id_country);
                });

            migrationBuilder.CreateTable(
                name: "eshop_admin_filter",
                schema: "ESHOP",
                columns: table => new
                {
                    id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    employee = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    shop = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    controller = table.Column<string>(type: "NVARCHAR2(60)", maxLength: 60, nullable: false),
                    action = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    filter = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    filter_id = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_admin_filter_id", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "eshop_alias",
                schema: "ESHOP",
                columns: table => new
                {
                    id_alias = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    alias = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false),
                    search = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_alias_id_alias", x => x.id_alias);
                });

            migrationBuilder.CreateTable(
                name: "eshop_api_client",
                schema: "ESHOP",
                columns: table => new
                {
                    id_api_client = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    client_id = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    client_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    client_secret = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    enabled = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    scopes = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    external_issuer = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    lifetime = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 3600)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_api_client_id_api_client", x => x.id_api_client);
                });

            migrationBuilder.CreateTable(
                name: "eshop_attachment",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attachment = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    file = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    file_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    file_size = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    mime = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attachment_id_attachment", x => x.id_attachment);
                });

            migrationBuilder.CreateTable(
                name: "eshop_attachment_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attachment = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attachment_lang_id_attachment", x => new { x.id_attachment, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_attribute_group = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    position = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_id_attribute", x => x.id_attribute);
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    is_color_group = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    group_type = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    position = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_id_attribute_group", x => x.id_attribute_group);
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    public_name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_lang_id_attribute_group", x => new { x.id_attribute_group, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_shop = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_shop_id_attribute_group", x => new { x.id_attribute_group, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_lang_id_attribute", x => new { x.id_attribute, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_attribute_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_shop = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_shop_id_attribute", x => new { x.id_attribute, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_authorization_role",
                schema: "ESHOP",
                columns: table => new
                {
                    id_authorization_role = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    slug = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_authorization_role_id_authorization_role", x => x.id_authorization_role);
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_reference = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    url = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    shipping_handling = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    range_behavior = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    is_module = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    is_free = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    shipping_external = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    need_range = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    external_module_name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    shipping_method = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    max_width = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0),
                    max_height = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0),
                    max_depth = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0),
                    max_weight = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    grade = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_id_carrier", x => x.id_carrier);
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_group_id_carrier", x => new { x.id_carrier, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    delay = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_lang_id_lang", x => new { x.id_lang, x.id_shop, x.id_carrier });
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_shop_id_carrier", x => new { x.id_carrier, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier_tax_rules_group_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_tax_rules_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_tax_rules_group_shop_id_carrier", x => new { x.id_carrier, x.id_tax_rules_group, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_carrier_zone",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_zone_id_carrier", x => new { x.id_carrier, x.id_zone });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    delivery_option = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address_delivery = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address_invoice = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_guest = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    secure_key = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false, defaultValue: "-1"),
                    recyclable = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    gift = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    gift_message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    mobile_theme = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    allow_seperated_package = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    checkout_session_data = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_id_cart", x => x.id_cart);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_cart_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_cart_rule_id_cart", x => new { x.id_cart, x.id_cart_rule });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_product",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address_delivery = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customization = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_product_id_cart", x => new { x.id_cart, x.id_product, x.id_product_attribute, x.id_customization, x.id_address_delivery });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_from = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_to = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity_per_user = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    priority = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    partial_use = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    code = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: false),
                    minimum_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    minimum_amount_tax = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    minimum_amount_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    minimum_amount_shipping = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    country_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    carrier_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    group_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    cart_rule_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    product_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    shop_restriction = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    free_shipping = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    reduction_percent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    reduction_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    reduction_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reduction_product = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    reduction_exclude_special = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    gift_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    gift_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    highlight = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_id_cart_rule", x => x.id_cart_rule);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_carrier_id_cart_rule", x => new { x.id_cart_rule, x.id_carrier });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_combination",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule_1 = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart_rule_2 = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_combination_id_cart_rule_1", x => new { x.id_cart_rule_1, x.id_cart_rule_2 });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_country",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_country_id_cart_rule", x => new { x.id_cart_rule, x.id_country });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_group_id_cart_rule", x => new { x.id_cart_rule, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_lang_id_cart_rule", x => new { x.id_cart_rule, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product_rule_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    type = table.Column<string>(type: "NVARCHAR2(13)", maxLength: 13, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_id_product_rule", x => x.id_product_rule);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_rule_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_group_id_product_rule_group", x => x.id_product_rule_group);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule_value",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_item = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_value_id_product_rule", x => new { x.id_product_rule, x.id_item });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_shop_id_cart_rule", x => new { x.id_cart_rule, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_category",
                schema: "ESHOP",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_parent = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop_default = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    level_depth = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    nleft = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    nright = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    redirect_type = table.Column<string>(type: "NVARCHAR2(3)", maxLength: 3, nullable: false, defaultValue: "301"),
                    id_type_redirected = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    is_root_category = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_id_category", x => x.id_category);
                });

            migrationBuilder.CreateTable(
                name: "eshop_category_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_group_id_category", x => new { x.id_category, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_category_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    additional_description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    link_rewrite = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    meta_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_lang_id_category", x => new { x.id_category, x.id_shop, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_category_product",
                schema: "ESHOP",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_product_id_category", x => new { x.id_category, x.id_product });
                });

            migrationBuilder.CreateTable(
                name: "eshop_category_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_category = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_shop = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_shop_id_category", x => new { x.id_category, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_cms_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    indexation = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_id_cms", x => x.id_cms);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_category",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_parent = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    level_depth = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_id_cms_category", x => x.id_cms_category);
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_category_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    link_rewrite = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    meta_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_lang_id_cms_category", x => new { x.id_cms_category, x.id_shop, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_category_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_shop_id_cms_category", x => new { x.id_cms_category, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    meta_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    head_seo_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)"),
                    content = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    link_rewrite = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_lang_id_cms", x => new { x.id_cms, x.id_shop, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_role",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms_role = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_cms = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_role_id_cms_role", x => new { x.id_cms_role, x.id_cms });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_role_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms_role = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_role_lang_id_cms_role", x => new { x.id_cms_role, x.id_lang, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_cms_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_shop_id_cms", x => new { x.id_cms, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_configuration",
                schema: "ESHOP",
                columns: table => new
                {
                    id_configuration = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_id_configuration", x => x.id_configuration);
                });

            migrationBuilder.CreateTable(
                name: "eshop_configuration_kpi",
                schema: "ESHOP",
                columns: table => new
                {
                    id_configuration_kpi = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_kpi_id_configuration_kpi", x => x.id_configuration_kpi);
                });

            migrationBuilder.CreateTable(
                name: "eshop_configuration_kpi_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_configuration_kpi = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_kpi_lang_id_configuration_kpi", x => new { x.id_configuration_kpi, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_configuration_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_configuration = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_lang_id_configuration", x => new { x.id_configuration, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_connections",
                schema: "ESHOP",
                columns: table => new
                {
                    id_connections = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_guest = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_page = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ip_address = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    http_referer = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_id_connections", x => x.id_connections);
                });

            migrationBuilder.CreateTable(
                name: "eshop_connections_page",
                schema: "ESHOP",
                columns: table => new
                {
                    id_connections = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_page = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    time_start = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    time_end = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_page_id_connections", x => new { x.id_connections, x.id_page, x.time_start });
                });

            migrationBuilder.CreateTable(
                name: "eshop_connections_source",
                schema: "ESHOP",
                columns: table => new
                {
                    id_connections_source = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_connections = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    http_referer = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    request_uri = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    keywords = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_source_id_connections_source", x => x.id_connections_source);
                });

            migrationBuilder.CreateTable(
                name: "eshop_contact",
                schema: "ESHOP",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    email = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    customer_service = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    position = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_id_contact", x => x.id_contact);
                });

            migrationBuilder.CreateTable(
                name: "eshop_contact_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_lang_id_contact", x => new { x.id_contact, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_contact_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_shop_id_contact", x => new { x.id_contact, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_country",
                schema: "ESHOP",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    iso_code = table.Column<string>(type: "NVARCHAR2(3)", maxLength: 3, nullable: false),
                    call_prefix = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    contains_states = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    need_identification_number = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    need_zip_code = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    zip_code_format = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: false, defaultValue: ""),
                    display_tax_label = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_id_country", x => x.id_country);
                });

            migrationBuilder.CreateTable(
                name: "eshop_country_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_lang_id_country", x => new { x.id_country, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_country_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_shop_id_country", x => new { x.id_country, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_currency",
                schema: "ESHOP",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    iso_code = table.Column<string>(type: "NVARCHAR2(3)", maxLength: 3, nullable: false, defaultValue: "0"),
                    numeric_iso_code = table.Column<string>(type: "NVARCHAR2(3)", maxLength: 3, nullable: true, defaultValueSql: "(NULL)"),
                    precision = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 6),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    unofficial = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    modified = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_id_currency", x => x.id_currency);
                });

            migrationBuilder.CreateTable(
                name: "eshop_currency_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    symbol = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    pattern = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_lang_id_currency", x => new { x.id_currency, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_currency_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_shop_id_currency", x => new { x.id_currency, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_gender = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_default_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_risk = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    company = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    siret = table.Column<string>(type: "NVARCHAR2(14)", maxLength: 14, nullable: true, defaultValueSql: "(NULL)"),
                    ape = table.Column<string>(type: "NVARCHAR2(6)", maxLength: 6, nullable: true, defaultValueSql: "(NULL)"),
                    firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    passwd = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    last_passwd_gen = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    birthday = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    newsletter = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    ip_registration_newsletter = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: true, defaultValueSql: "(NULL)"),
                    newsletter_date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    optin = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    website = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)"),
                    outstanding_allow_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    show_public_prices = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    max_payment_days = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 60L),
                    secure_key = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false, defaultValue: "-1"),
                    note = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    is_guest = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    deleted = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    reset_password_token = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    reset_password_validity = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    asp_net_user_id = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_id_customer", x => x.id_customer);
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_group_id_customer", x => new { x.id_customer, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer_message",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customer_message = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_customer_thread = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    file_name = table.Column<string>(type: "NVARCHAR2(18)", maxLength: 18, nullable: true, defaultValueSql: "(NULL)"),
                    ip_address = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)"),
                    user_agent = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    @private = table.Column<short>(name: "private", type: "NUMBER(5)", nullable: false),
                    read = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_message_id_customer_message", x => x.id_customer_message);
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer_message_sync_imap",
                schema: "ESHOP",
                columns: table => new
                {
                    md5_header = table.Column<byte[]>(type: "RAW(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer_session",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customer_session = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    token = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_session_id_customer_session", x => x.id_customer_session);
                });

            migrationBuilder.CreateTable(
                name: "eshop_customer_thread",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customer_thread = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_contact = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    status = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: false, defaultValue: "open"),
                    email = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    token = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_thread_id_customer_thread", x => x.id_customer_thread);
                });

            migrationBuilder.CreateTable(
                name: "eshop_customization",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customization = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_address_delivery = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    quantity_refunded = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    quantity_returned = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    in_cart = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_id_customization", x => new { x.id_customization, x.id_cart, x.id_product, x.id_address_delivery });
                });

            migrationBuilder.CreateTable(
                name: "eshop_customization_field",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customization_field = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    type = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    required = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    is_module = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    is_deleted = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_field_id_customization_field", x => x.id_customization_field);
                });

            migrationBuilder.CreateTable(
                name: "eshop_customization_field_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customization_field = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_field_lang_id_customization_field", x => new { x.id_customization_field, x.id_lang, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_customized_data",
                schema: "ESHOP",
                columns: table => new
                {
                    id_customization = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    type = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    index = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: false),
                    id_module = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customized_data_id_customization", x => new { x.id_customization, x.type, x.index });
                });

            migrationBuilder.CreateTable(
                name: "eshop_date_range",
                schema: "ESHOP",
                columns: table => new
                {
                    id_date_range = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    time_start = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    time_end = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_date_range_id_date_range", x => x.id_date_range);
                });

            migrationBuilder.CreateTable(
                name: "eshop_delivery",
                schema: "ESHOP",
                columns: table => new
                {
                    id_delivery = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_range_price = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_range_weight = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_delivery_id_delivery", x => x.id_delivery);
                });

            migrationBuilder.CreateTable(
                name: "eshop_employee",
                schema: "ESHOP",
                columns: table => new
                {
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_profile = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    passwd = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    last_passwd_gen = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    stats_date_from = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    stats_date_to = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_from = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_to = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_option = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    preselect_date_range = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    bo_color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    bo_theme = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    bo_css = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    default_tab = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    bo_width = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    bo_menu = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    optin = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)"),
                    id_last_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_last_customer_message = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_last_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    last_connection_date = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    reset_password_token = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    reset_password_validity = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    has_enabled_gravatar = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_id_employee", x => x.id_employee);
                });

            migrationBuilder.CreateTable(
                name: "eshop_employee_session",
                schema: "ESHOP",
                columns: table => new
                {
                    id_employee_session = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    token = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_session_id_employee_session", x => x.id_employee_session);
                });

            migrationBuilder.CreateTable(
                name: "eshop_employee_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_shop_id_employee", x => new { x.id_employee, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_id_feature", x => x.id_feature);
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_flag",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature_flag = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false),
                    type = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false, defaultValue: "env,dotenv,db"),
                    state = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    label_wording = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false, defaultValue: ""),
                    label_domain = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    description_wording = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false, defaultValue: ""),
                    description_domain = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    stability = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false, defaultValue: "beta")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_flag_id_feature_flag", x => x.id_feature_flag);
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_lang_id_feature", x => new { x.id_feature, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_product",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_feature_value = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_product_id_feature", x => new { x.id_feature, x.id_product, x.id_feature_value });
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_shop_id_feature", x => new { x.id_feature, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_value",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature_value = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_feature = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    custom = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)"),
                    position = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_value_id_feature_value", x => x.id_feature_value);
                });

            migrationBuilder.CreateTable(
                name: "eshop_feature_value_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_feature_value = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_value_lang_id_feature_value", x => new { x.id_feature_value, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_gender",
                schema: "ESHOP",
                columns: table => new
                {
                    id_gender = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    type = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_gender_id_gender", x => x.id_gender);
                });

            migrationBuilder.CreateTable(
                name: "eshop_gender_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_gender = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_gender_lang_id_gender", x => new { x.id_gender, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    reduction = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    price_display_method = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    show_prices = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_id_group", x => x.id_group);
                });

            migrationBuilder.CreateTable(
                name: "eshop_group_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_lang_id_group", x => new { x.id_group, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_group_reduction",
                schema: "ESHOP",
                columns: table => new
                {
                    id_group_reduction = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_category = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(5,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_reduction_id_group_reduction", x => x.id_group_reduction);
                });

            migrationBuilder.CreateTable(
                name: "eshop_group_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_shop_id_group", x => new { x.id_group, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_guest",
                schema: "ESHOP",
                columns: table => new
                {
                    id_guest = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_operating_system = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_web_browser = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    javascript = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValue: (short)0),
                    screen_resolution_x = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    screen_resolution_y = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    screen_color = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)"),
                    sun_java = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    adobe_flash = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    adobe_director = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    apple_quicktime = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    real_player = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    windows_media = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    accept_language = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: true, defaultValueSql: "(NULL)"),
                    mobile_theme = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_guest_id_guest", x => x.id_guest);
                });

            migrationBuilder.CreateTable(
                name: "eshop_hook",
                schema: "ESHOP",
                columns: table => new
                {
                    id_hook = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false),
                    title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    position = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_id_hook", x => x.id_hook);
                });

            migrationBuilder.CreateTable(
                name: "eshop_hook_alias",
                schema: "ESHOP",
                columns: table => new
                {
                    id_hook_alias = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    alias = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_alias_id_hook_alias", x => x.id_hook_alias);
                });

            migrationBuilder.CreateTable(
                name: "eshop_hook_module",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_hook = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    position = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_module_id_module", x => new { x.id_module, x.id_hook, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_hook_module_exceptions",
                schema: "ESHOP",
                columns: table => new
                {
                    id_hook_module_exceptions = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_hook = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    file_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_module_exceptions_id_hook_module_exceptions", x => x.id_hook_module_exceptions);
                });

            migrationBuilder.CreateTable(
                name: "eshop_image",
                schema: "ESHOP",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    position = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    cover = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_id_image", x => x.id_image);
                });

            migrationBuilder.CreateTable(
                name: "eshop_image_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    legend = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_lang_id_image", x => new { x.id_image, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_image_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    cover = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_shop_id_image", x => new { x.id_image, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_image_type",
                schema: "ESHOP",
                columns: table => new
                {
                    id_image_type = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    width = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    height = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    products = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    categories = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    manufacturers = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    suppliers = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    stores = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    theme_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_type_id_image_type", x => x.id_image_type);
                });

            migrationBuilder.CreateTable(
                name: "eshop_import_match",
                schema: "ESHOP",
                columns: table => new
                {
                    id_import_match = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    match = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    skip = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_import_match_id_import_match", x => x.id_import_match);
                });

            migrationBuilder.CreateTable(
                name: "eshop_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    iso_code = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: false),
                    language_code = table.Column<string>(type: "NVARCHAR2(5)", maxLength: 5, nullable: false),
                    locale = table.Column<string>(type: "NVARCHAR2(5)", maxLength: 5, nullable: false),
                    date_format_lite = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    date_format_full = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    is_rtl = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_lang_id_lang", x => x.id_lang);
                });

            migrationBuilder.CreateTable(
                name: "eshop_lang_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_shop = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_lang_shop_id_lang", x => new { x.id_lang, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_log",
                schema: "ESHOP",
                columns: table => new
                {
                    id_log = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    severity = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    error_code = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    object_type = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    object_id = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    in_all_shops = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_log_id_log", x => x.id_log);
                });

            migrationBuilder.CreateTable(
                name: "eshop_mail",
                schema: "ESHOP",
                columns: table => new
                {
                    id_mail = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    recipient = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    template = table.Column<string>(type: "NVARCHAR2(62)", maxLength: 62, nullable: false),
                    subject = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_mail_id_mail", x => x.id_mail);
                });

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer",
                schema: "ESHOP",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_id_manufacturer", x => x.id_manufacturer);
                });

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    short_description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    meta_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_lang_id_manufacturer", x => new { x.id_manufacturer, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_shop_id_manufacturer", x => new { x.id_manufacturer, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_memcached_servers",
                schema: "ESHOP",
                columns: table => new
                {
                    id_memcached_server = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ip = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: false),
                    port = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    weight = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_memcached_servers_id_memcached_server", x => x.id_memcached_server);
                });

            migrationBuilder.CreateTable(
                name: "eshop_message",
                schema: "ESHOP",
                columns: table => new
                {
                    id_message = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_cart = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    @private = table.Column<byte>(name: "private", type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_message_id_message", x => x.id_message);
                });

            migrationBuilder.CreateTable(
                name: "eshop_message_readed",
                schema: "ESHOP",
                columns: table => new
                {
                    id_message = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_message_readed_id_message", x => new { x.id_message, x.id_employee });
                });

            migrationBuilder.CreateTable(
                name: "eshop_meta",
                schema: "ESHOP",
                columns: table => new
                {
                    id_meta = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    page = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    configurable = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_meta_id_meta", x => x.id_meta);
                });

            migrationBuilder.CreateTable(
                name: "eshop_meta_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_meta = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    title = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)"),
                    description = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    url_rewrite = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_meta_lang_id_meta", x => new { x.id_meta, x.id_shop, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    version = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_id_module", x => x.id_module);
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_access",
                schema: "ESHOP",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_authorization_role = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_access_id_profile", x => new { x.id_profile, x.id_authorization_role });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_reference = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_carrier_id_module", x => new { x.id_module, x.id_shop, x.id_reference });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_country",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_country_id_module", x => new { x.id_module, x.id_shop, x.id_country });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_currency",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_currency = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_currency_id_module", x => new { x.id_module, x.id_shop, x.id_currency });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_group_id_module", x => new { x.id_module, x.id_shop, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_history",
                schema: "ESHOP",
                columns: table => new
                {
                    id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_employee = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_module = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_history_id", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_preference",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module_preference = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_employee = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    module = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false),
                    interest = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)"),
                    favorite = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_preference_id_module_preference", x => x.id_module_preference);
                });

            migrationBuilder.CreateTable(
                name: "eshop_module_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    enable_device = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)7)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_shop_id_module", x => new { x.id_module, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_mutation",
                schema: "ESHOP",
                columns: table => new
                {
                    id_mutation = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    mutation_table = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    mutation_row_id = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    mutation_action = table.Column<string>(type: "NVARCHAR2(6)", maxLength: 6, nullable: true, defaultValueSql: "(NULL)"),
                    mutator_type = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true, defaultValueSql: "(NULL)"),
                    mutator_identifier = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    mutation_details = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_mutation_id_mutation", x => x.id_mutation);
                });

            migrationBuilder.CreateTable(
                name: "eshop_operating_system",
                schema: "ESHOP",
                columns: table => new
                {
                    id_operating_system = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_operating_system_id_operating_system", x => x.id_operating_system);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_carrier = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_invoice = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    tracking_number = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_carrier_id_order_carrier", x => x.id_order_carrier);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_cart_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_invoice = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 0L),
                    name = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: false),
                    value = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    value_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    free_shipping = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_cart_rule_id_order_cart_rule", x => x.id_order_cart_rule);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_detail",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_detail = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_invoice = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 0L),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_id = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_attribute_id = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_customization = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 0L),
                    product_name = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    product_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_quantity_in_stock = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    product_quantity_refunded = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_quantity_return = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_quantity_reinjected = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_percent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    reduction_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_amount_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_amount_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    group_reduction = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    product_quantity_discount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    product_ean13 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)"),
                    product_isbn = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    product_upc = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    product_mpn = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    product_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    product_supplier_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    product_weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    id_tax_rules_group = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 0L),
                    tax_computation_method = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    tax_name = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: false),
                    tax_rate = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    ecotax_tax_rate = table.Column<decimal>(type: "decimal(5,3)", nullable: false),
                    discount_quantity_applied = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    download_hash = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    download_nb = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 0L),
                    download_deadline = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    total_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    purchase_supplier_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    original_product_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    original_wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_refunded_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_refunded_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_detail_id_order_detail", x => x.id_order_detail);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_detail_tax",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_detail = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_tax = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    unit_amount = table.Column<decimal>(type: "decimal(16,6)", nullable: false),
                    total_amount = table.Column<decimal>(type: "decimal(16,6)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_history",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_history = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_history_id_order_history", x => x.id_order_history);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_invoice = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_order = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    number = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    delivery_number = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    delivery_date = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    total_discount_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_discount_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products_wt = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shipping_tax_computation_method = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    total_wrapping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_wrapping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shop_address = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    note = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_invoice_id_order_invoice", x => x.id_order_invoice);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice_payment",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_invoice = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_payment = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_invoice_payment_id_order_invoice", x => new { x.id_order_invoice, x.id_order_payment });
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice_tax",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_invoice = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    type = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false),
                    id_tax = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(10,6)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_message",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_message = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_message_id_order_message", x => x.id_order_message);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_message_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_message = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_message_lang_id_order_message", x => new { x.id_order_message, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_payment",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_payment = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    order_reference = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    payment_method = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    transaction_id = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)"),
                    card_number = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)"),
                    card_brand = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)"),
                    card_expiration = table.Column<string>(type: "NCHAR(7)", fixedLength: true, maxLength: 7, nullable: true, defaultValueSql: "(NULL)"),
                    card_holder = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    id_employee = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_payment_id_order_payment", x => x.id_order_payment);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_return",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_return = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    state = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    question = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_id_order_return", x => x.id_order_return);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_return_detail",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_return = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_detail = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customization = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_detail_id_order_return", x => new { x.id_order_return, x.id_order_detail, x.id_customization });
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_return_state",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_return_state = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_state_id_order_return_state", x => x.id_order_return_state);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_return_state_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_return_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_state_lang_id_order_return_state", x => new { x.id_order_return_state, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_slip",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_slip = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    total_products_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_products_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_shipping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_shipping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shipping_cost_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    partial = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    order_slip_type = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_slip_id_order_slip", x => x.id_order_slip);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_slip_detail",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_slip = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_order_detail = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    unit_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    unit_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_price_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_price_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    amount_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    amount_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_slip_detail_id_order_slip", x => new { x.id_order_slip, x.id_order_detail });
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_state",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    invoice = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValue: (byte)0),
                    send_email = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    module_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    unremovable = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    hidden = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    logable = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    delivery = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    shipped = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    paid = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    pdf_invoice = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    pdf_delivery = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_state_id_order_state", x => x.id_order_state);
                });

            migrationBuilder.CreateTable(
                name: "eshop_order_state_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    template = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_state_lang_id_order_state", x => new { x.id_order_state, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_orders",
                schema: "ESHOP",
                columns: table => new
                {
                    id_order = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    reference = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address_delivery = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address_invoice = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    current_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    secure_key = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false, defaultValue: "-1"),
                    payment = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    module = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    recyclable = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    gift = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    gift_message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    mobile_theme = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    total_discounts = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_discounts_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_discounts_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_real = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products_wt = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    carrier_tax_rate = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    total_wrapping = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_wrapping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_wrapping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    round_mode = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)2),
                    round_type = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    invoice_number = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    delivery_number = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    invoice_date = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    delivery_date = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    valid = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    note = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    session_id = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true),
                    gw_session_id = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_orders_id_order", x => x.id_order);
                });

            migrationBuilder.CreateTable(
                name: "eshop_pack",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_pack = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_item = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute_item = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_pack_id_product_pack", x => new { x.id_product_pack, x.id_product_item, x.id_product_attribute_item });
                });

            migrationBuilder.CreateTable(
                name: "eshop_page",
                schema: "ESHOP",
                columns: table => new
                {
                    id_page = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_page_type = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_object = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_id_page", x => x.id_page);
                });

            migrationBuilder.CreateTable(
                name: "eshop_page_type",
                schema: "ESHOP",
                columns: table => new
                {
                    id_page_type = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_type_id_page_type", x => x.id_page_type);
                });

            migrationBuilder.CreateTable(
                name: "eshop_page_viewed",
                schema: "ESHOP",
                columns: table => new
                {
                    id_page = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_date_range = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    counter = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_viewed_id_page", x => new { x.id_page, x.id_date_range, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_manufacturer = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_category_default = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_default = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_tax_rules_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    on_sale = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    online_only = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    ean13 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)"),
                    isbn = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    upc = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    mpn = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    minimal_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unity = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    unit_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_ratio = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    additional_shipping_cost = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    supplier_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    location = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    width = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    height = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    depth = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    out_of_stock = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 2L),
                    additional_delivery_times = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    quantity_discount = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValue: (short)0),
                    customizable = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    uploadable_files = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    text_fields = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    redirect_type = table.Column<string>(type: "NVARCHAR2(13)", maxLength: 13, nullable: false, defaultValue: "default"),
                    id_type_redirected = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    available_for_order = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    available_date = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    show_condition = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    condition = table.Column<string>(type: "NVARCHAR2(11)", maxLength: 11, nullable: false, defaultValue: "new"),
                    show_price = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    indexed = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    visibility = table.Column<string>(type: "NVARCHAR2(7)", maxLength: 7, nullable: false, defaultValue: "both"),
                    cache_is_pack = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    cache_has_attachments = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    is_virtual = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    cache_default_attribute = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    advanced_stock_management = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    pack_stock_type = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 3L),
                    state = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    product_type = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_id_product", x => x.id_product);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attachment",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_attachment = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attachment_id_product", x => new { x.id_product, x.id_attachment });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    supplier_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    ean13 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)"),
                    isbn = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    upc = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    mpn = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_impact = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    default_on = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)"),
                    minimal_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    available_date = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_id_product_attribute", x => x.id_product_attribute);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_combination",
                schema: "ESHOP",
                columns: table => new
                {
                    id_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_combination_id_attribute", x => new { x.id_attribute, x.id_product_attribute });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_image",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_image = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_image_id_product_attribute", x => new { x.id_product_attribute, x.id_image });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    available_now = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    available_later = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_lang_id_product_attribute", x => new { x.id_product_attribute, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_impact = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    default_on = table.Column<byte>(type: "NUMBER(3)", nullable: true, defaultValueSql: "(NULL)"),
                    minimal_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    available_date = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_shop_id_product_attribute", x => new { x.id_product_attribute, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_carrier_reference = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_carrier_id_product", x => new { x.id_product, x.id_carrier_reference, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_country_tax",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_country = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_tax = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_country_tax_id_product", x => new { x.id_product, x.id_country });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_download",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_download = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    display_filename = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    filename = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_expiration = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    nb_days_accessible = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    nb_downloadable = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValue: 1L),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    is_shareable = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_download_id_product_download", x => x.id_product_download);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_group_reduction_cache",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(5,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_group_reduction_cache_id_product", x => new { x.id_product, x.id_group });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    description_short = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    link_rewrite = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)"),
                    meta_title = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    available_now = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    available_later = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    delivery_in_stock = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    delivery_out_stock = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_lang_id_product", x => new { x.id_product, x.id_shop, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_sale",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    sale_nbr = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_upd = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_sale_id_product", x => x.id_product);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_category_default = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    id_tax_rules_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    on_sale = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    online_only = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    minimal_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unity = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    unit_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_ratio = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    additional_shipping_cost = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    customizable = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    uploadable_files = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    text_fields = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    redirect_type = table.Column<string>(type: "NVARCHAR2(13)", maxLength: 13, nullable: false, defaultValue: "default"),
                    id_type_redirected = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    available_for_order = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    available_date = table.Column<string>(type: "NVARCHAR2(10)", nullable: true, defaultValueSql: "(NULL)"),
                    show_condition = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    condition = table.Column<string>(type: "NVARCHAR2(11)", maxLength: 11, nullable: false, defaultValue: "new"),
                    show_price = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    indexed = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    visibility = table.Column<string>(type: "NVARCHAR2(7)", maxLength: 7, nullable: false, defaultValue: "both"),
                    cache_default_attribute = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    advanced_stock_management = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    pack_stock_type = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 3L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_shop_id_product", x => new { x.id_product, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_supplier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    product_supplier_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    product_supplier_price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_supplier_id_product_supplier", x => x.id_product_supplier);
                });

            migrationBuilder.CreateTable(
                name: "eshop_product_tag",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_tag = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_tag_id_product", x => new { x.id_product, x.id_tag });
                });

            migrationBuilder.CreateTable(
                name: "eshop_profile",
                schema: "ESHOP",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_profile_id_profile", x => x.id_profile);
                });

            migrationBuilder.CreateTable(
                name: "eshop_profile_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_profile = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_profile_lang_id_profile", x => new { x.id_profile, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_quick_access",
                schema: "ESHOP",
                columns: table => new
                {
                    id_quick_access = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    new_window = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    link = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_quick_access_id_quick_access", x => x.id_quick_access);
                });

            migrationBuilder.CreateTable(
                name: "eshop_quick_access_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_quick_access = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_quick_access_lang_id_quick_access", x => new { x.id_quick_access, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_range_price",
                schema: "ESHOP",
                columns: table => new
                {
                    id_range_price = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    delimiter1 = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    delimiter2 = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_range_price_id_range_price", x => x.id_range_price);
                });

            migrationBuilder.CreateTable(
                name: "eshop_range_weight",
                schema: "ESHOP",
                columns: table => new
                {
                    id_range_weight = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    delimiter1 = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    delimiter2 = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_range_weight_id_range_weight", x => x.id_range_weight);
                });

            migrationBuilder.CreateTable(
                name: "eshop_request_sql",
                schema: "ESHOP",
                columns: table => new
                {
                    id_request_sql = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    sql = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_request_sql_id_request_sql", x => x.id_request_sql);
                });

            migrationBuilder.CreateTable(
                name: "eshop_required_field",
                schema: "ESHOP",
                columns: table => new
                {
                    id_required_field = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    object_name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    field_name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_required_field_id_required_field", x => x.id_required_field);
                });

            migrationBuilder.CreateTable(
                name: "eshop_risk",
                schema: "ESHOP",
                columns: table => new
                {
                    id_risk = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    percent = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_risk_id_risk", x => x.id_risk);
                });

            migrationBuilder.CreateTable(
                name: "eshop_risk_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_risk = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_risk_lang_id_risk", x => new { x.id_risk, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_search_engine",
                schema: "ESHOP",
                columns: table => new
                {
                    id_search_engine = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    server = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    getvar = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_engine_id_search_engine", x => x.id_search_engine);
                });

            migrationBuilder.CreateTable(
                name: "eshop_search_index",
                schema: "ESHOP",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_word = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    weight = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_index_id_word", x => new { x.id_word, x.id_product });
                });

            migrationBuilder.CreateTable(
                name: "eshop_search_word",
                schema: "ESHOP",
                columns: table => new
                {
                    id_word = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    word = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_word_id_word", x => x.id_word);
                });

            migrationBuilder.CreateTable(
                name: "eshop_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_shop = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop_group = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    color = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    id_category = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    theme_name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    deleted = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_id_shop", x => x.id_shop);
                });

            migrationBuilder.CreateTable(
                name: "eshop_shop_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_shop_group = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    color = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    share_customer = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    share_order = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    share_stock = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    deleted = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_group_id_shop_group", x => x.id_shop_group);
                });

            migrationBuilder.CreateTable(
                name: "eshop_shop_url",
                schema: "ESHOP",
                columns: table => new
                {
                    id_shop_url = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    domain = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    domain_ssl = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    physical_uri = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    virtual_uri = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    main = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_url_id_shop_url", x => x.id_shop_url);
                });

            migrationBuilder.CreateTable(
                name: "eshop_smarty_cache",
                schema: "ESHOP",
                columns: table => new
                {
                    id_smarty_cache = table.Column<string>(type: "NCHAR(40)", fixedLength: true, maxLength: 40, nullable: false),
                    name = table.Column<string>(type: "NCHAR(40)", fixedLength: true, maxLength: 40, nullable: false),
                    cache_id = table.Column<string>(type: "NVARCHAR2(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)"),
                    modified = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    content = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_cache_id_smarty_cache", x => x.id_smarty_cache);
                });

            migrationBuilder.CreateTable(
                name: "eshop_smarty_last_flush",
                schema: "ESHOP",
                columns: table => new
                {
                    type = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: false),
                    last_flush = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_last_flush_type", x => x.type);
                });

            migrationBuilder.CreateTable(
                name: "eshop_smarty_lazy_cache",
                schema: "ESHOP",
                columns: table => new
                {
                    template_hash = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false, defaultValue: ""),
                    cache_id = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false, defaultValue: ""),
                    compile_id = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false, defaultValue: ""),
                    filepath = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: ""),
                    last_update = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_lazy_cache_template_hash", x => new { x.template_hash, x.cache_id, x.compile_id });
                });

            migrationBuilder.CreateTable(
                name: "eshop_specific_price",
                schema: "ESHOP",
                columns: table => new
                {
                    id_specific_price = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_specific_price_rule = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_cart = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_customer = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    from_quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    reduction_type = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    from = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    to = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_id_specific_price", x => x.id_specific_price);
                });

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_priority",
                schema: "ESHOP",
                columns: table => new
                {
                    id_specific_price_priority = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    priority = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_priority_id_specific_price_priority", x => new { x.id_specific_price_priority, x.id_product });
                });

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_specific_price_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValue: 1L),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    from_quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    reduction = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    reduction_type = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                    from = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    to = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_rule_id_specific_price_rule", x => x.id_specific_price_rule);
                });

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule_condition",
                schema: "ESHOP",
                columns: table => new
                {
                    id_specific_price_rule_condition = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_specific_price_rule_condition_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    type = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    value = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_rule_condition_id_specific_price_rule_condition", x => x.id_specific_price_rule_condition);
                });

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule_condition_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_specific_price_rule_condition_group = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_specific_price_rule = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_rule_condition_group_id_specific_price_rule_condition_group", x => new { x.id_specific_price_rule_condition_group, x.id_specific_price_rule });
                });

            migrationBuilder.CreateTable(
                name: "eshop_state",
                schema: "ESHOP",
                columns: table => new
                {
                    id_state = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    iso_code = table.Column<string>(type: "NVARCHAR2(7)", maxLength: 7, nullable: false),
                    tax_behavior = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_state_id_state", x => x.id_state);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock",
                schema: "ESHOP",
                columns: table => new
                {
                    id_stock = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    ean13 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)"),
                    isbn = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    upc = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    mpn = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    physical_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    usable_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_id_stock", x => x.id_stock);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_available",
                schema: "ESHOP",
                columns: table => new
                {
                    id_stock_available = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    physical_quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    reserved_quantity = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    depends_on_stock = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    out_of_stock = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    location = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_available_id_stock_available", x => x.id_stock_available);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt",
                schema: "ESHOP",
                columns: table => new
                {
                    id_stock_mvt = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_stock = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_order = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValueSql: "(NULL)"),
                    id_supply_order = table.Column<int>(type: "NUMBER(10)", nullable: true, defaultValue: 0),
                    id_stock_mvt_reason = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_employee = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    employee_lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    employee_firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    physical_quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    sign = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    last_wa = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    current_wa = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    referer = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_id_stock_mvt", x => x.id_stock_mvt);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt_reason",
                schema: "ESHOP",
                columns: table => new
                {
                    id_stock_mvt_reason = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    sign = table.Column<short>(type: "NUMBER(5)", nullable: false, defaultValue: (short)1),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_reason_id_stock_mvt_reason", x => x.id_stock_mvt_reason);
                });

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt_reason_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_stock_mvt_reason = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_reason_lang_id_stock_mvt_reason", x => new { x.id_stock_mvt_reason, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_store",
                schema: "ESHOP",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_country = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_state = table.Column<long>(type: "NUMBER(19)", nullable: true, defaultValueSql: "(NULL)"),
                    city = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    postcode = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: false),
                    latitude = table.Column<decimal>(type: "decimal(13,8)", nullable: true, defaultValueSql: "(NULL)"),
                    longitude = table.Column<decimal>(type: "decimal(13,8)", nullable: true, defaultValueSql: "(NULL)"),
                    phone = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)"),
                    fax = table.Column<string>(type: "NVARCHAR2(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)"),
                    email = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_id_store", x => x.id_store);
                });

            migrationBuilder.CreateTable(
                name: "eshop_store_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    address1 = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    address2 = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    hours = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    note = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_lang_id_store", x => new { x.id_store, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_store_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_shop_id_store", x => new { x.id_store, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_supplier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_id_supplier", x => x.id_supplier);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supplier_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    meta_title = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    meta_description = table.Column<string>(type: "NVARCHAR2(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_lang_id_supplier", x => new { x.id_supplier, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_supplier_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_shop_id_supplier", x => new { x.id_supplier, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_supplier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    supplier_name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_supply_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_ref_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_delivery_expected = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    total_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_with_discount_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_tax = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_ti = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_value_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    is_template = table.Column<short>(type: "NUMBER(5)", nullable: true, defaultValue: (short)0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_id_supply_order", x => x.id_supply_order);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_detail",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order_detail = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_supply_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    supplier_reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false),
                    ean13 = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)"),
                    isbn = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    upc = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)"),
                    mpn = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)"),
                    exchange_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    unit_price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    quantity_expected = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity_received = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_value_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    price_with_discount_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    tax_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    tax_value = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    price_ti = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    tax_value_with_order_discount = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    price_with_order_discount_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_detail_id_supply_order_detail", x => x.id_supply_order_detail);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_history",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order_history = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_supply_order = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    employee_lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValue: ""),
                    employee_firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValue: ""),
                    id_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_history_id_supply_order_history", x => x.id_supply_order_history);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_receipt_history",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order_receipt_history = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_supply_order_detail = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    employee_lastname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValue: ""),
                    employee_firstname = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValue: ""),
                    id_supply_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantity = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_receipt_history_id_supply_order_receipt_history", x => x.id_supply_order_receipt_history);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_state",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    delivery_note = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    editable = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    receipt_state = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    pending_receipt = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    enclosed = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    color = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_state_id_supply_order_state", x => x.id_supply_order_state);
                });

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_state_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_supply_order_state = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_state_lang_id_supply_order_state", x => new { x.id_supply_order_state, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_tab",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tab = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_parent = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    position = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    module = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    class_name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    route_name = table.Column<string>(type: "NVARCHAR2(256)", maxLength: 256, nullable: true, defaultValueSql: "(NULL)"),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    enabled = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    icon = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)"),
                    wording = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)"),
                    wording_domain = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_id_tab", x => x.id_tab);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tab_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tab = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_lang_id_tab", x => new { x.id_tab, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_tab_module_preference",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tab_module_preference = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_employee = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_tab = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    module = table.Column<string>(type: "NVARCHAR2(191)", maxLength: 191, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_module_preference_id_tab_module_preference", x => x.id_tab_module_preference);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tag",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tag = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tag_id_tag", x => x.id_tag);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tag_count",
                schema: "ESHOP",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_tag = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    counter = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tag_count_id_group", x => new { x.id_group, x.id_tag });
                });

            migrationBuilder.CreateTable(
                name: "eshop_tax",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tax = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    rate = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false, defaultValue: (byte)1),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_id_tax", x => x.id_tax);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tax_lang",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tax = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_lang = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_lang_id_tax", x => new { x.id_tax, x.id_lang });
                });

            migrationBuilder.CreateTable(
                name: "eshop_tax_rule",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tax_rule = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_tax_rules_group = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_country = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    id_state = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    zipcode_from = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: false),
                    zipcode_to = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: false),
                    id_tax = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    behavior = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rule_id_tax_rule", x => x.id_tax_rule);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tax_rules_group",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tax_rules_group = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    active = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false),
                    date_add = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "TIMESTAMP(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rules_group_id_tax_rules_group", x => x.id_tax_rules_group);
                });

            migrationBuilder.CreateTable(
                name: "eshop_tax_rules_group_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_tax_rules_group = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rules_group_shop_id_tax_rules_group", x => new { x.id_tax_rules_group, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_timezone",
                schema: "ESHOP",
                columns: table => new
                {
                    id_timezone = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_timezone_id_timezone", x => x.id_timezone);
                });

            migrationBuilder.CreateTable(
                name: "eshop_translation",
                schema: "ESHOP",
                columns: table => new
                {
                    id_translation = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_lang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    key = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    translation = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    domain = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    theme = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_translation_id_translation", x => x.id_translation);
                });

            migrationBuilder.CreateTable(
                name: "eshop_warehouse",
                schema: "ESHOP",
                columns: table => new
                {
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_currency = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_address = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_employee = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    reference = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "NVARCHAR2(45)", maxLength: 45, nullable: false),
                    management_type = table.Column<string>(type: "NVARCHAR2(4)", maxLength: 4, nullable: false, defaultValue: "WA"),
                    deleted = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_id_warehouse", x => x.id_warehouse);
                });

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_carrier",
                schema: "ESHOP",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_carrier_id_warehouse", x => new { x.id_warehouse, x.id_carrier });
                });

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_product_location",
                schema: "ESHOP",
                columns: table => new
                {
                    id_warehouse_product_location = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_product = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_product_attribute = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    location = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_product_location_id_warehouse_product_location", x => x.id_warehouse_product_location);
                });

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_warehouse = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_shop_id_warehouse", x => new { x.id_warehouse, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_web_browser",
                schema: "ESHOP",
                columns: table => new
                {
                    id_web_browser = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_web_browser_id_web_browser", x => x.id_web_browser);
                });

            migrationBuilder.CreateTable(
                name: "eshop_webservice_account",
                schema: "ESHOP",
                columns: table => new
                {
                    id_webservice_account = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    key = table.Column<string>(type: "NVARCHAR2(32)", maxLength: 32, nullable: false),
                    description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    class_name = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false, defaultValue: "WebserviceRequest"),
                    is_module = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    module_name = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true, defaultValueSql: "(NULL)"),
                    active = table.Column<short>(type: "NUMBER(5)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_account_id_webservice_account", x => x.id_webservice_account);
                });

            migrationBuilder.CreateTable(
                name: "eshop_webservice_account_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_webservice_account = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_account_shop_id_webservice_account", x => new { x.id_webservice_account, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop_webservice_permission",
                schema: "ESHOP",
                columns: table => new
                {
                    id_webservice_permission = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    resource = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    method = table.Column<string>(type: "NVARCHAR2(6)", maxLength: 6, nullable: false),
                    id_webservice_account = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_permission_id_webservice_permission", x => x.id_webservice_permission);
                });

            migrationBuilder.CreateTable(
                name: "eshop_zone",
                schema: "ESHOP",
                columns: table => new
                {
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    name = table.Column<string>(type: "NVARCHAR2(64)", maxLength: 64, nullable: false),
                    active = table.Column<byte>(type: "NUMBER(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_zone_id_zone", x => x.id_zone);
                });

            migrationBuilder.CreateTable(
                name: "eshop_zone_shop",
                schema: "ESHOP",
                columns: table => new
                {
                    id_zone = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_shop = table.Column<long>(type: "NUMBER(19)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_zone_shop_id_zone", x => new { x.id_zone, x.id_shop });
                });

            migrationBuilder.CreateTable(
                name: "eshop.eshop_image_data",
                schema: "ESHOP",
                columns: table => new
                {
                    Id = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    id_image = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    UniqueId = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    data = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Path = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_eshop_image_datum_id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "eshop.eshop_session_user",
                columns: table => new
                {
                    Id = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    UserId = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false),
                    SessionId = table.Column<string>(type: "NVARCHAR2(450)", maxLength: 450, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop.eshop_session_user", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopHomePageSliderImageLangs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IdImage = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    IdLang = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Link = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopHomePageSliderImageLangs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopHomePageSliderImages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IdImage = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    Order = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    IdSlider = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopHomePageSliderImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopHomePageSliders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Active = table.Column<bool>(type: "BOOLEAN", nullable: false),
                    Hook = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    LazyLoad = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopHomePageSliders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopHomePageSliderShops",
                columns: table => new
                {
                    Id = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IdSlider = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    IdShop = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopHomePageSliderShops", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopProductsProductTabs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    IdProduct = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    IdCategory = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    Name = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Position = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopProductsProductTabs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EshopProductTabLangs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    TabId = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    LangId = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    Title = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Text = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EshopProductTabLangs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    RoleId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ClaimValue = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    UserId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    ClaimValue = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    UserId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    RoleId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR2(450)", nullable: false),
                    Value = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "(\"NormalizedName\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "(\"NormalizedUserName\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IDX_564352A15FCA037F",
                schema: "ESHOP",
                table: "eshop_access",
                column: "id_profile");

            migrationBuilder.CreateIndex(
                name: "IDX_564352A18C6DE0E5",
                schema: "ESHOP",
                table: "eshop_access",
                column: "id_authorization_role");

            migrationBuilder.CreateIndex(
                name: "address_customer",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_country",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "id_manufacturer",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_manufacturer");

            migrationBuilder.CreateIndex(
                name: "id_state",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "id_supplier",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "id_warehouse",
                schema: "ESHOP",
                table: "eshop_address",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "eshop_admin_filter$admin_filter_search_id_idx",
                schema: "ESHOP",
                table: "eshop_admin_filter",
                columns: new[] { "employee", "shop", "controller", "action", "filter_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_alias$alias",
                schema: "ESHOP",
                table: "eshop_alias",
                column: "alias",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_api_client$api_client_client_id_idx",
                schema: "ESHOP",
                table: "eshop_api_client",
                columns: new[] { "client_id", "external_issuer" },
                unique: true,
                filter: "\"external_issuer\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "eshop_api_client$api_client_client_name_idx",
                schema: "ESHOP",
                table: "eshop_api_client",
                columns: new[] { "client_name", "external_issuer" },
                unique: true,
                filter: "\"external_issuer\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "attribute_group",
                schema: "ESHOP",
                table: "eshop_attribute",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_4653726C67A664FB",
                schema: "ESHOP",
                table: "eshop_attribute_group_lang",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_4653726CBA299860",
                schema: "ESHOP",
                table: "eshop_attribute_group_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_DB30BAAC274A50A0",
                schema: "ESHOP",
                table: "eshop_attribute_group_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_DB30BAAC67A664FB",
                schema: "ESHOP",
                table: "eshop_attribute_group_shop",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_3ABE46A77A4F53DC",
                schema: "ESHOP",
                table: "eshop_attribute_lang",
                column: "id_attribute");

            migrationBuilder.CreateIndex(
                name: "IDX_3ABE46A7BA299860",
                schema: "ESHOP",
                table: "eshop_attribute_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_A7DD8E67274A50A0",
                schema: "ESHOP",
                table: "eshop_attribute_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_A7DD8E677A4F53DC",
                schema: "ESHOP",
                table: "eshop_attribute_shop",
                column: "id_attribute");

            migrationBuilder.CreateIndex(
                name: "eshop_authorization_role$slug",
                schema: "ESHOP",
                table: "eshop_authorization_role",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "deleted",
                schema: "ESHOP",
                table: "eshop_carrier",
                columns: new[] { "deleted", "active" });

            migrationBuilder.CreateIndex(
                name: "reference",
                schema: "ESHOP",
                table: "eshop_carrier",
                columns: new[] { "id_reference", "deleted", "active" });

            migrationBuilder.CreateIndex(
                name: "id_shop",
                schema: "ESHOP",
                table: "eshop_carrier_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "cart_customer",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_address_delivery",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_address_delivery");

            migrationBuilder.CreateIndex(
                name: "id_address_invoice",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_address_invoice");

            migrationBuilder.CreateIndex(
                name: "id_carrier",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "id_currency",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_currency");

            migrationBuilder.CreateIndex(
                name: "id_guest",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_guest");

            migrationBuilder.CreateIndex(
                name: "id_lang",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_shop_2",
                schema: "ESHOP",
                table: "eshop_cart",
                columns: new[] { "id_shop", "date_upd" });

            migrationBuilder.CreateIndex(
                name: "id_shop_group",
                schema: "ESHOP",
                table: "eshop_cart",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop1",
                schema: "ESHOP",
                table: "eshop_cart",
                columns: new[] { "id_shop", "date_add" });

            migrationBuilder.CreateIndex(
                name: "id_cart_rule",
                schema: "ESHOP",
                table: "eshop_cart_cart_rule",
                column: "id_cart_rule");

            migrationBuilder.CreateIndex(
                name: "id_cart_order",
                schema: "ESHOP",
                table: "eshop_cart_product",
                columns: new[] { "id_cart", "date_add", "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_product_attribute",
                schema: "ESHOP",
                table: "eshop_cart_product",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "date_from",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                column: "date_from");

            migrationBuilder.CreateIndex(
                name: "date_to",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                column: "date_to");

            migrationBuilder.CreateIndex(
                name: "group_restriction",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                columns: new[] { "group_restriction", "active", "date_to" });

            migrationBuilder.CreateIndex(
                name: "group_restriction_2",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                columns: new[] { "group_restriction", "active", "highlight", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_customer",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                columns: new[] { "id_customer", "active", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_customer_2",
                schema: "ESHOP",
                table: "eshop_cart_rule",
                columns: new[] { "id_customer", "active", "highlight", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_cart_rule_1",
                schema: "ESHOP",
                table: "eshop_cart_rule_combination",
                column: "id_cart_rule_1");

            migrationBuilder.CreateIndex(
                name: "id_cart_rule_2",
                schema: "ESHOP",
                table: "eshop_cart_rule_combination",
                column: "id_cart_rule_2");

            migrationBuilder.CreateIndex(
                name: "activenleft",
                schema: "ESHOP",
                table: "eshop_category",
                columns: new[] { "active", "nleft" });

            migrationBuilder.CreateIndex(
                name: "activenright",
                schema: "ESHOP",
                table: "eshop_category",
                columns: new[] { "active", "nright" });

            migrationBuilder.CreateIndex(
                name: "category_parent",
                schema: "ESHOP",
                table: "eshop_category",
                column: "id_parent");

            migrationBuilder.CreateIndex(
                name: "level_depth",
                schema: "ESHOP",
                table: "eshop_category",
                column: "level_depth");

            migrationBuilder.CreateIndex(
                name: "nleftrightactive",
                schema: "ESHOP",
                table: "eshop_category",
                columns: new[] { "nleft", "nright", "active" });

            migrationBuilder.CreateIndex(
                name: "nright",
                schema: "ESHOP",
                table: "eshop_category",
                column: "nright");

            migrationBuilder.CreateIndex(
                name: "id_category",
                schema: "ESHOP",
                table: "eshop_category_group",
                column: "id_category");

            migrationBuilder.CreateIndex(
                name: "id_group",
                schema: "ESHOP",
                table: "eshop_category_group",
                column: "id_group");

            migrationBuilder.CreateIndex(
                name: "category_name",
                schema: "ESHOP",
                table: "eshop_category_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_category1",
                schema: "ESHOP",
                table: "eshop_category_product",
                columns: new[] { "id_category", "position" });

            migrationBuilder.CreateIndex(
                name: "id_product",
                schema: "ESHOP",
                table: "eshop_category_product",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "category_parent1",
                schema: "ESHOP",
                table: "eshop_cms_category",
                column: "id_parent");

            migrationBuilder.CreateIndex(
                name: "category_name1",
                schema: "ESHOP",
                table: "eshop_cms_category_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_shop2",
                schema: "ESHOP",
                table: "eshop_cms_category_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_cms_role$name",
                schema: "ESHOP",
                table: "eshop_cms_role",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop3",
                schema: "ESHOP",
                table: "eshop_cms_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_shop_group1",
                schema: "ESHOP",
                table: "eshop_configuration",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop4",
                schema: "ESHOP",
                table: "eshop_configuration",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "name",
                schema: "ESHOP",
                table: "eshop_configuration",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_shop_group2",
                schema: "ESHOP",
                table: "eshop_configuration_kpi",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop5",
                schema: "ESHOP",
                table: "eshop_configuration_kpi",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "name1",
                schema: "ESHOP",
                table: "eshop_configuration_kpi",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "date_add",
                schema: "ESHOP",
                table: "eshop_connections",
                column: "date_add");

            migrationBuilder.CreateIndex(
                name: "id_guest1",
                schema: "ESHOP",
                table: "eshop_connections",
                column: "id_guest");

            migrationBuilder.CreateIndex(
                name: "id_page",
                schema: "ESHOP",
                table: "eshop_connections",
                column: "id_page");

            migrationBuilder.CreateIndex(
                name: "connections",
                schema: "ESHOP",
                table: "eshop_connections_source",
                column: "id_connections");

            migrationBuilder.CreateIndex(
                name: "http_referer",
                schema: "ESHOP",
                table: "eshop_connections_source",
                column: "http_referer");

            migrationBuilder.CreateIndex(
                name: "orderby",
                schema: "ESHOP",
                table: "eshop_connections_source",
                column: "date_add");

            migrationBuilder.CreateIndex(
                name: "request_uri",
                schema: "ESHOP",
                table: "eshop_connections_source",
                column: "request_uri");

            migrationBuilder.CreateIndex(
                name: "id_shop6",
                schema: "ESHOP",
                table: "eshop_contact_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "country_",
                schema: "ESHOP",
                table: "eshop_country",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "country_iso_code",
                schema: "ESHOP",
                table: "eshop_country",
                column: "iso_code");

            migrationBuilder.CreateIndex(
                name: "id_shop7",
                schema: "ESHOP",
                table: "eshop_country_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "currency_iso_code",
                schema: "ESHOP",
                table: "eshop_currency",
                column: "iso_code");

            migrationBuilder.CreateIndex(
                name: "id_shop8",
                schema: "ESHOP",
                table: "eshop_currency_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "customer_login",
                schema: "ESHOP",
                table: "eshop_customer_group",
                column: "id_group");

            migrationBuilder.CreateIndex(
                name: "id_customer1",
                schema: "ESHOP",
                table: "eshop_customer_group",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_customer_thread",
                schema: "ESHOP",
                table: "eshop_customer_message",
                column: "id_customer_thread");

            migrationBuilder.CreateIndex(
                name: "id_employee",
                schema: "ESHOP",
                table: "eshop_customer_message",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_product1",
                schema: "ESHOP",
                table: "eshop_customer_message",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "md5_header_index",
                schema: "ESHOP",
                table: "eshop_customer_message_sync_imap",
                column: "md5_header");

            migrationBuilder.CreateIndex(
                name: "id_contact",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_contact");

            migrationBuilder.CreateIndex(
                name: "id_customer2",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_lang1",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_order",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_product2",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop9",
                schema: "ESHOP",
                table: "eshop_customer_thread",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_cart_product",
                schema: "ESHOP",
                table: "eshop_customization",
                columns: new[] { "id_cart", "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_product_attribute1",
                schema: "ESHOP",
                table: "eshop_customization",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product3",
                schema: "ESHOP",
                table: "eshop_customization_field",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_carrier1",
                schema: "ESHOP",
                table: "eshop_delivery",
                columns: new[] { "id_carrier", "id_zone" });

            migrationBuilder.CreateIndex(
                name: "id_range_price",
                schema: "ESHOP",
                table: "eshop_delivery",
                column: "id_range_price");

            migrationBuilder.CreateIndex(
                name: "id_range_weight",
                schema: "ESHOP",
                table: "eshop_delivery",
                column: "id_range_weight");

            migrationBuilder.CreateIndex(
                name: "id_zone",
                schema: "ESHOP",
                table: "eshop_delivery",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "employee_login",
                schema: "ESHOP",
                table: "eshop_employee",
                columns: new[] { "email", "passwd" });

            migrationBuilder.CreateIndex(
                name: "id_employee_passwd",
                schema: "ESHOP",
                table: "eshop_employee",
                columns: new[] { "id_employee", "passwd" });

            migrationBuilder.CreateIndex(
                name: "id_profile",
                schema: "ESHOP",
                table: "eshop_employee",
                column: "id_profile");

            migrationBuilder.CreateIndex(
                name: "IDX_1D8DF9EBBA299860",
                schema: "ESHOP",
                table: "eshop_employee",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_B10E26A1D449934",
                schema: "ESHOP",
                table: "eshop_employee_session",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_shop10",
                schema: "ESHOP",
                table: "eshop_employee_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_feature_flag$UNIQ_91700F175E237E06",
                schema: "ESHOP",
                table: "eshop_feature_flag",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_lang2",
                schema: "ESHOP",
                table: "eshop_feature_lang",
                columns: new[] { "id_lang", "name" });

            migrationBuilder.CreateIndex(
                name: "id_feature_value",
                schema: "ESHOP",
                table: "eshop_feature_product",
                column: "id_feature_value");

            migrationBuilder.CreateIndex(
                name: "id_product4",
                schema: "ESHOP",
                table: "eshop_feature_product",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop11",
                schema: "ESHOP",
                table: "eshop_feature_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "feature",
                schema: "ESHOP",
                table: "eshop_feature_value",
                column: "id_feature");

            migrationBuilder.CreateIndex(
                name: "id_gender",
                schema: "ESHOP",
                table: "eshop_gender_lang",
                column: "id_gender");

            migrationBuilder.CreateIndex(
                name: "eshop_group_reduction$id_group",
                schema: "ESHOP",
                table: "eshop_group_reduction",
                columns: new[] { "id_group", "id_category" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop12",
                schema: "ESHOP",
                table: "eshop_group_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_customer3",
                schema: "ESHOP",
                table: "eshop_guest",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_operating_system",
                schema: "ESHOP",
                table: "eshop_guest",
                column: "id_operating_system");

            migrationBuilder.CreateIndex(
                name: "id_web_browser",
                schema: "ESHOP",
                table: "eshop_guest",
                column: "id_web_browser");

            migrationBuilder.CreateIndex(
                name: "eshop_hook$hook_name",
                schema: "ESHOP",
                table: "eshop_hook",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_hook_alias$alias",
                schema: "ESHOP",
                table: "eshop_hook_alias",
                column: "alias",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_hook",
                schema: "ESHOP",
                table: "eshop_hook_module",
                column: "id_hook");

            migrationBuilder.CreateIndex(
                name: "id_module",
                schema: "ESHOP",
                table: "eshop_hook_module",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "position",
                schema: "ESHOP",
                table: "eshop_hook_module",
                columns: new[] { "id_shop", "position" });

            migrationBuilder.CreateIndex(
                name: "id_hook1",
                schema: "ESHOP",
                table: "eshop_hook_module_exceptions",
                column: "id_hook");

            migrationBuilder.CreateIndex(
                name: "id_module1",
                schema: "ESHOP",
                table: "eshop_hook_module_exceptions",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "eshop_image$id_product_cover",
                schema: "ESHOP",
                table: "eshop_image",
                columns: new[] { "id_product", "cover" },
                unique: true,
                filter: "\"cover\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "eshop_image$idx_product_image",
                schema: "ESHOP",
                table: "eshop_image",
                columns: new[] { "id_image", "id_product", "cover" },
                unique: true,
                filter: "\"cover\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "image_product",
                schema: "ESHOP",
                table: "eshop_image",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_image",
                schema: "ESHOP",
                table: "eshop_image_lang",
                column: "id_image");

            migrationBuilder.CreateIndex(
                name: "eshop_image_shop$id_product",
                schema: "ESHOP",
                table: "eshop_image_shop",
                columns: new[] { "id_product", "id_shop", "cover" },
                unique: true,
                filter: "\"cover\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "id_shop13",
                schema: "ESHOP",
                table: "eshop_image_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_image_type$UNIQ_907C95215E237E0614E48A3B",
                schema: "ESHOP",
                table: "eshop_image_type",
                columns: new[] { "name", "theme_name" },
                unique: true,
                filter: "\"theme_name\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IDX_2F43BFC7274A50A0",
                schema: "ESHOP",
                table: "eshop_lang_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_2F43BFC7BA299860",
                schema: "ESHOP",
                table: "eshop_lang_shop",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "recipient",
                schema: "ESHOP",
                table: "eshop_mail",
                column: "recipient");

            migrationBuilder.CreateIndex(
                name: "id_shop14",
                schema: "ESHOP",
                table: "eshop_manufacturer_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_cart",
                schema: "ESHOP",
                table: "eshop_message",
                column: "id_cart");

            migrationBuilder.CreateIndex(
                name: "id_customer4",
                schema: "ESHOP",
                table: "eshop_message",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_employee1",
                schema: "ESHOP",
                table: "eshop_message",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "message_order",
                schema: "ESHOP",
                table: "eshop_message",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "eshop_meta$page",
                schema: "ESHOP",
                table: "eshop_meta",
                column: "page",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_lang3",
                schema: "ESHOP",
                table: "eshop_meta_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_shop15",
                schema: "ESHOP",
                table: "eshop_meta_lang",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "name2",
                schema: "ESHOP",
                table: "eshop_module",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_module2",
                schema: "ESHOP",
                table: "eshop_module_currency",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "eshop_module_preference$employee_module",
                schema: "ESHOP",
                table: "eshop_module_preference",
                columns: new[] { "id_employee", "module" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop16",
                schema: "ESHOP",
                table: "eshop_module_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_carrier2",
                schema: "ESHOP",
                table: "eshop_order_carrier",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "id_order_invoice",
                schema: "ESHOP",
                table: "eshop_order_carrier",
                column: "id_order_invoice");

            migrationBuilder.CreateIndex(
                name: "id_order1",
                schema: "ESHOP",
                table: "eshop_order_carrier",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_cart_rule1",
                schema: "ESHOP",
                table: "eshop_order_cart_rule",
                column: "id_cart_rule");

            migrationBuilder.CreateIndex(
                name: "id_order2",
                schema: "ESHOP",
                table: "eshop_order_cart_rule",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_order_id_order_detail",
                schema: "ESHOP",
                table: "eshop_order_detail",
                columns: new[] { "id_order", "id_order_detail" });

            migrationBuilder.CreateIndex(
                name: "id_tax_rules_group",
                schema: "ESHOP",
                table: "eshop_order_detail",
                column: "id_tax_rules_group");

            migrationBuilder.CreateIndex(
                name: "order_detail_order",
                schema: "ESHOP",
                table: "eshop_order_detail",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "product_attribute_id",
                schema: "ESHOP",
                table: "eshop_order_detail",
                column: "product_attribute_id");

            migrationBuilder.CreateIndex(
                name: "product_id",
                schema: "ESHOP",
                table: "eshop_order_detail",
                columns: new[] { "product_id", "product_attribute_id" });

            migrationBuilder.CreateIndex(
                name: "id_order_detail",
                schema: "ESHOP",
                table: "eshop_order_detail_tax",
                column: "id_order_detail");

            migrationBuilder.CreateIndex(
                name: "id_tax",
                schema: "ESHOP",
                table: "eshop_order_detail_tax",
                column: "id_tax");

            migrationBuilder.CreateIndex(
                name: "id_employee2",
                schema: "ESHOP",
                table: "eshop_order_history",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_order_state",
                schema: "ESHOP",
                table: "eshop_order_history",
                column: "id_order_state");


            migrationBuilder.CreateIndex(
                name: "order_reference",
                schema: "ESHOP",
                table: "eshop_order_payment",
                column: "order_reference");

            migrationBuilder.CreateIndex(
                name: "order_return_customer",
                schema: "ESHOP",
                table: "eshop_order_return",
                column: "id_customer");


            migrationBuilder.CreateIndex(
                name: "order_slip_customer",
                schema: "ESHOP",
                table: "eshop_order_slip",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "module_name",
                schema: "ESHOP",
                table: "eshop_order_state",
                column: "module_name");

            migrationBuilder.CreateIndex(
                name: "product_item",
                schema: "ESHOP",
                table: "eshop_pack",
                columns: new[] { "id_product_item", "id_product_attribute_item" });

            migrationBuilder.CreateIndex(
                name: "id_object",
                schema: "ESHOP",
                table: "eshop_page",
                column: "id_object");

            migrationBuilder.CreateIndex(
                name: "id_page_type",
                schema: "ESHOP",
                table: "eshop_page",
                column: "id_page_type");


            migrationBuilder.CreateIndex(
                name: "id_category_default",
                schema: "ESHOP",
                table: "eshop_product",
                column: "id_category_default");

            migrationBuilder.CreateIndex(
                name: "indexed",
                schema: "ESHOP",
                table: "eshop_product",
                column: "indexed");

            migrationBuilder.CreateIndex(
                name: "product_manufacturer",
                schema: "ESHOP",
                table: "eshop_product",
                columns: new[] { "id_manufacturer", "id_product" });

            migrationBuilder.CreateIndex(
                name: "product_supplier",
                schema: "ESHOP",
                table: "eshop_product",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "reference_idx",
                schema: "ESHOP",
                table: "eshop_product",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "state",
                schema: "ESHOP",
                table: "eshop_product",
                columns: new[] { "state", "date_upd" });

            migrationBuilder.CreateIndex(
                name: "supplier_reference_idx",
                schema: "ESHOP",
                table: "eshop_product",
                column: "supplier_reference");

            migrationBuilder.CreateIndex(
                name: "eshop_product_attribute$product_default",
                schema: "ESHOP",
                table: "eshop_product_attribute",
                columns: new[] { "id_product", "default_on" },
                unique: true,
                filter: "\"default_on\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "id_product_id_product_attribute",
                schema: "ESHOP",
                table: "eshop_product_attribute",
                columns: new[] { "id_product_attribute", "id_product" });

            migrationBuilder.CreateIndex(
                name: "product_attribute_product",
                schema: "ESHOP",
                table: "eshop_product_attribute",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "reference1",
                schema: "ESHOP",
                table: "eshop_product_attribute",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "supplier_reference",
                schema: "ESHOP",
                table: "eshop_product_attribute",
                column: "supplier_reference");

            migrationBuilder.CreateIndex(
                name: "id_image1",
                schema: "ESHOP",
                table: "eshop_product_attribute_image",
                column: "id_image");

            migrationBuilder.CreateIndex(
                name: "eshop_product_attribute_shop$id_product",
                schema: "ESHOP",
                table: "eshop_product_attribute_shop",
                columns: new[] { "id_product", "id_shop", "default_on" },
                unique: true,
                filter: "\"default_on\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "eshop_product_download$id_product",
                schema: "ESHOP",
                table: "eshop_product_download",
                column: "id_product",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "product_active",
                schema: "ESHOP",
                table: "eshop_product_download",
                columns: new[] { "id_product", "active" });

            migrationBuilder.CreateIndex(
                name: "id_lang4",
                schema: "ESHOP",
                table: "eshop_product_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "name4",
                schema: "ESHOP",
                table: "eshop_product_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "quantity",
                schema: "ESHOP",
                table: "eshop_product_sale",
                column: "quantity");

            migrationBuilder.CreateIndex(
                name: "date_add2",
                schema: "ESHOP",
                table: "eshop_product_shop",
                columns: new[] { "date_add", "active", "visibility" });

            migrationBuilder.CreateIndex(
                name: "id_category_default1",
                schema: "ESHOP",
                table: "eshop_product_shop",
                column: "id_category_default");

            migrationBuilder.CreateIndex(
                name: "indexed1",
                schema: "ESHOP",
                table: "eshop_product_shop",
                columns: new[] { "indexed", "active", "id_product" });

            migrationBuilder.CreateIndex(
                name: "shop_tax",
                schema: "ESHOP",
                table: "eshop_product_shop",
                columns: new[] { "id_shop", "id_tax_rules_group" });

            migrationBuilder.CreateIndex(
                name: "eshop_product_supplier$id_product",
                schema: "ESHOP",
                table: "eshop_product_supplier",
                columns: new[] { "id_product", "id_product_attribute", "id_supplier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_supplier1",
                schema: "ESHOP",
                table: "eshop_product_supplier",
                columns: new[] { "id_supplier", "id_product" });

            migrationBuilder.CreateIndex(
                name: "id_lang5",
                schema: "ESHOP",
                table: "eshop_product_tag",
                columns: new[] { "id_lang", "id_tag" });

            migrationBuilder.CreateIndex(
                name: "id_tag",
                schema: "ESHOP",
                table: "eshop_product_tag",
                column: "id_tag");

            migrationBuilder.CreateIndex(
                name: "eshop_range_price$id_carrier",
                schema: "ESHOP",
                table: "eshop_range_price",
                columns: new[] { "id_carrier", "delimiter1", "delimiter2" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_range_weight$id_carrier",
                schema: "ESHOP",
                table: "eshop_range_weight",
                columns: new[] { "id_carrier", "delimiter1", "delimiter2" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "object_name",
                schema: "ESHOP",
                table: "eshop_required_field",
                column: "object_name");

            migrationBuilder.CreateIndex(
                name: "id_risk",
                schema: "ESHOP",
                table: "eshop_risk_lang",
                column: "id_risk");

            migrationBuilder.CreateIndex(
                name: "id_product5",
                schema: "ESHOP",
                table: "eshop_search_index",
                columns: new[] { "id_product", "weight" });

            migrationBuilder.CreateIndex(
                name: "eshop_search_word$id_lang",
                schema: "ESHOP",
                table: "eshop_search_word",
                columns: new[] { "id_lang", "id_shop", "word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_CBDFBB9EF5C9E40",
                schema: "ESHOP",
                table: "eshop_shop",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "eshop_shop_url$full_shop_url",
                schema: "ESHOP",
                table: "eshop_shop_url",
                columns: new[] { "domain", "physical_uri", "virtual_uri" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_shop_url$full_shop_url_ssl",
                schema: "ESHOP",
                table: "eshop_shop_url",
                columns: new[] { "domain_ssl", "physical_uri", "virtual_uri" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop17",
                schema: "ESHOP",
                table: "eshop_shop_url",
                columns: new[] { "id_shop", "main" });

            migrationBuilder.CreateIndex(
                name: "IDX_279F19DA274A50A0",
                schema: "ESHOP",
                table: "eshop_shop_url",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "cache_id",
                schema: "ESHOP",
                table: "eshop_smarty_cache",
                column: "cache_id");

            migrationBuilder.CreateIndex(
                name: "modified",
                schema: "ESHOP",
                table: "eshop_smarty_cache",
                column: "modified");

            migrationBuilder.CreateIndex(
                name: "name5",
                schema: "ESHOP",
                table: "eshop_smarty_cache",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "eshop_specific_price$id_product_2",
                schema: "ESHOP",
                table: "eshop_specific_price",
                columns: new[] { "id_product", "id_product_attribute", "id_customer", "id_cart", "from", "to", "id_shop", "id_shop_group", "id_currency", "id_country", "id_group", "from_quantity", "id_specific_price_rule" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "from",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "from");

            migrationBuilder.CreateIndex(
                name: "from_quantity",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "from_quantity");

            migrationBuilder.CreateIndex(
                name: "id_cart1",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "id_cart");

            migrationBuilder.CreateIndex(
                name: "id_customer5",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute3",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product6",
                schema: "ESHOP",
                table: "eshop_specific_price",
                columns: new[] { "id_product", "id_shop", "id_currency", "id_country", "id_group", "id_customer", "from_quantity", "from", "to" });

            migrationBuilder.CreateIndex(
                name: "id_shop18",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_specific_price_rule",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "id_specific_price_rule");

            migrationBuilder.CreateIndex(
                name: "to",
                schema: "ESHOP",
                table: "eshop_specific_price",
                column: "to");

            migrationBuilder.CreateIndex(
                name: "eshop_specific_price_priority$id_product",
                schema: "ESHOP",
                table: "eshop_specific_price_priority",
                column: "id_product",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_product7",
                schema: "ESHOP",
                table: "eshop_specific_price_rule",
                columns: new[] { "id_shop", "id_currency", "id_country", "id_group", "from_quantity", "from", "to" });

            migrationBuilder.CreateIndex(
                name: "id_specific_price_rule_condition_group",
                schema: "ESHOP",
                table: "eshop_specific_price_rule_condition",
                column: "id_specific_price_rule_condition_group");

            migrationBuilder.CreateIndex(
                name: "id_country1",
                schema: "ESHOP",
                table: "eshop_state",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "id_zone1",
                schema: "ESHOP",
                table: "eshop_state",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "name6",
                schema: "ESHOP",
                table: "eshop_state",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute4",
                schema: "ESHOP",
                table: "eshop_stock",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product8",
                schema: "ESHOP",
                table: "eshop_stock",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_warehouse1",
                schema: "ESHOP",
                table: "eshop_stock",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "eshop_stock_available$product_sqlstock",
                schema: "ESHOP",
                table: "eshop_stock_available",
                columns: new[] { "id_product", "id_product_attribute", "id_shop", "id_shop_group" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_product_attribute5",
                schema: "ESHOP",
                table: "eshop_stock_available",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product9",
                schema: "ESHOP",
                table: "eshop_stock_available",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop_group3",
                schema: "ESHOP",
                table: "eshop_stock_available",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop19",
                schema: "ESHOP",
                table: "eshop_stock_available",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_stock",
                schema: "ESHOP",
                table: "eshop_stock_mvt",
                column: "id_stock");

            migrationBuilder.CreateIndex(
                name: "id_stock_mvt_reason",
                schema: "ESHOP",
                table: "eshop_stock_mvt",
                column: "id_stock_mvt_reason");

            migrationBuilder.CreateIndex(
                name: "id_shop20",
                schema: "ESHOP",
                table: "eshop_store_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_shop21",
                schema: "ESHOP",
                table: "eshop_supplier_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_supplier2",
                schema: "ESHOP",
                table: "eshop_supply_order",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "id_warehouse2",
                schema: "ESHOP",
                table: "eshop_supply_order",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "reference2",
                schema: "ESHOP",
                table: "eshop_supply_order",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute6",
                schema: "ESHOP",
                table: "eshop_supply_order_detail",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product_product_attribute",
                schema: "ESHOP",
                table: "eshop_supply_order_detail",
                columns: new[] { "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_supply_order",
                schema: "ESHOP",
                table: "eshop_supply_order_detail",
                columns: new[] { "id_supply_order", "id_product" });

            migrationBuilder.CreateIndex(
                name: "id_employee3",
                schema: "ESHOP",
                table: "eshop_supply_order_history",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_state1",
                schema: "ESHOP",
                table: "eshop_supply_order_history",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "id_supply_order1",
                schema: "ESHOP",
                table: "eshop_supply_order_history",
                column: "id_supply_order");

            migrationBuilder.CreateIndex(
                name: "id_supply_order_detail",
                schema: "ESHOP",
                table: "eshop_supply_order_receipt_history",
                column: "id_supply_order_detail");

            migrationBuilder.CreateIndex(
                name: "id_supply_order_state",
                schema: "ESHOP",
                table: "eshop_supply_order_receipt_history",
                column: "id_supply_order_state");

            migrationBuilder.CreateIndex(
                name: "IDX_CFD9262DBA299860",
                schema: "ESHOP",
                table: "eshop_tab_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_CFD9262DED47AB56",
                schema: "ESHOP",
                table: "eshop_tab_lang",
                column: "id_tab");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "eshop_access",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_accessory",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_address",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_address_format",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_admin_filter",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_alias",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_api_client",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attachment",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attachment_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_attribute_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_authorization_role",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier_tax_rules_group_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_carrier_zone",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_cart_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_product",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_combination",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_country",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule_value",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_category",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_category_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_category_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_category_product",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_category_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_category",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_category_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_category_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_role",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_role_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_cms_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_configuration",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_configuration_kpi",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_configuration_kpi_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_configuration_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_connections",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_connections_page",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_connections_source",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_contact",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_contact_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_contact_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_country",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_country_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_country_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_currency",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_currency_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_currency_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer_message",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer_message_sync_imap",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer_session",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customer_thread",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customization",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customization_field",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customization_field_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_customized_data",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_date_range",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_delivery",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_employee",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_employee_session",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_employee_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_flag",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_product",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_value",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_feature_value_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_gender",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_gender_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_group_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_group_reduction",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_group_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_guest",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_hook",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_hook_alias",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_hook_module",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_hook_module_exceptions",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_image",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_image_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_image_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_image_type",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_import_match",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_lang_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_log",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_mail",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_memcached_servers",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_message",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_message_readed",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_meta",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_meta_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_access",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_country",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_currency",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_history",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_preference",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_module_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_mutation",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_operating_system",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_cart_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_detail",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_detail_tax",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_history",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice_payment",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice_tax",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_message",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_message_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_payment",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_return",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_return_detail",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_return_state",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_return_state_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_slip",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_slip_detail",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_state",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_order_state_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_orders",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_pack",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_page",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_page_type",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_page_viewed",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attachment",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_combination",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_image",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_country_tax",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_download",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_group_reduction_cache",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_sale",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_supplier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_product_tag",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_profile",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_profile_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_quick_access",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_quick_access_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_range_price",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_range_weight",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_request_sql",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_required_field",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_risk",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_risk_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_search_engine",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_search_index",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_search_word",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_shop_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_shop_url",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_smarty_cache",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_smarty_last_flush",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_smarty_lazy_cache",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_specific_price",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_priority",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule_condition",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule_condition_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_state",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_stock",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_stock_available",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt_reason",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt_reason_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_store",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_store_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_store_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supplier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supplier_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supplier_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_detail",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_history",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_receipt_history",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_state",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_state_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tab",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tab_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tab_module_preference",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tag",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tag_count",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tax",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tax_lang",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tax_rule",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tax_rules_group",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_tax_rules_group_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_timezone",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_translation",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_warehouse",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_carrier",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_product_location",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_web_browser",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_webservice_account",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_webservice_account_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_webservice_permission",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_zone",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop_zone_shop",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop.eshop_image_data",
                schema: "ESHOP");

            migrationBuilder.DropTable(
                name: "eshop.eshop_session_user");

            migrationBuilder.DropTable(
                name: "EshopHomePageSliderImageLangs");

            migrationBuilder.DropTable(
                name: "EshopHomePageSliderImages");

            migrationBuilder.DropTable(
                name: "EshopHomePageSliders");

            migrationBuilder.DropTable(
                name: "EshopHomePageSliderShops");

            migrationBuilder.DropTable(
                name: "EshopProductsProductTabs");

            migrationBuilder.DropTable(
                name: "EshopProductTabLangs");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
