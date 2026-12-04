using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blazor.Shop.Data.MySql.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "eshop");

            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_access",
                schema: "eshop",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "bigint", nullable: false),
                    id_authorization_role = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_access_id_profile", x => new { x.id_profile, x.id_authorization_role });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_accessory",
                schema: "eshop",
                columns: table => new
                {
                    id_product_1 = table.Column<long>(type: "bigint", nullable: false),
                    id_product_2 = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_accessory_id_product_1", x => new { x.id_product_1, x.id_product_2 });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_address",
                schema: "eshop",
                columns: table => new
                {
                    id_address = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_state = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_manufacturer = table.Column<long>(type: "bigint", nullable: false),
                    id_supplier = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false),
                    alias = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    company = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    address1 = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    address2 = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    postcode = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    city = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    other = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phone_mobile = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vat_number = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dni = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_address_id_address", x => x.id_address);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_address_format",
                schema: "eshop",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    format = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_address_format_id_country", x => x.id_country);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_admin_filter",
                schema: "eshop",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    employee = table.Column<int>(type: "int", nullable: false),
                    shop = table.Column<int>(type: "int", nullable: false),
                    controller = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    action = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    filter = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    filter_id = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_admin_filter_id", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_alias",
                schema: "eshop",
                columns: table => new
                {
                    id_alias = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    alias = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    search = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_alias_id_alias", x => x.id_alias);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_api_client",
                schema: "eshop",
                columns: table => new
                {
                    id_api_client = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    client_id = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    client_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    client_secret = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    enabled = table.Column<short>(type: "smallint", nullable: false),
                    scopes = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    external_issuer = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    lifetime = table.Column<int>(type: "int", nullable: false, defaultValue: 3600)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_api_client_id_api_client", x => x.id_api_client);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attachment",
                schema: "eshop",
                columns: table => new
                {
                    id_attachment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    file = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    file_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    mime = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attachment_id_attachment", x => x.id_attachment);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attachment_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_attachment = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attachment_lang_id_attachment", x => new { x.id_attachment, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_attribute_group = table.Column<int>(type: "int", nullable: false),
                    color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_id_attribute", x => x.id_attribute);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    is_color_group = table.Column<short>(type: "smallint", nullable: false),
                    group_type = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_id_attribute_group", x => x.id_attribute_group);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "int", nullable: false),
                    id_lang = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    public_name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_lang_id_attribute_group", x => new { x.id_attribute_group, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute_group_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute_group = table.Column<int>(type: "int", nullable: false),
                    id_shop = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_group_shop_id_attribute_group", x => new { x.id_attribute_group, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "int", nullable: false),
                    id_lang = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_lang_id_attribute", x => new { x.id_attribute, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_attribute_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute = table.Column<int>(type: "int", nullable: false),
                    id_shop = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_attribute_shop_id_attribute", x => new { x.id_attribute, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_authorization_role",
                schema: "eshop",
                columns: table => new
                {
                    id_authorization_role = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    slug = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_authorization_role_id_authorization_role", x => x.id_authorization_role);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_reference = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    url = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    shipping_handling = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    range_behavior = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    is_module = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    is_free = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    shipping_external = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    need_range = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    external_module_name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    shipping_method = table.Column<int>(type: "int", nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false),
                    max_width = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    max_height = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    max_depth = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    max_weight = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    grade = table.Column<int>(type: "int", nullable: true, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_id_carrier", x => x.id_carrier);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier_group",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_group_id_carrier", x => new { x.id_carrier, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    delay = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_lang_id_lang", x => new { x.id_lang, x.id_shop, x.id_carrier });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_shop_id_carrier", x => new { x.id_carrier, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier_tax_rules_group_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_tax_rules_group_shop_id_carrier", x => new { x.id_carrier, x.id_tax_rules_group, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_carrier_zone",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_zone = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_carrier_zone_id_carrier", x => new { x.id_carrier, x.id_zone });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart",
                schema: "eshop",
                columns: table => new
                {
                    id_cart = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    delivery_option = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_address_delivery = table.Column<long>(type: "bigint", nullable: false),
                    id_address_invoice = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_guest = table.Column<long>(type: "bigint", nullable: false),
                    secure_key = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, defaultValue: "-1")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    recyclable = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    gift = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    gift_message = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mobile_theme = table.Column<short>(type: "smallint", nullable: false),
                    allow_seperated_package = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    checkout_session_data = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_id_cart", x => x.id_cart);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_cart_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_cart = table.Column<long>(type: "bigint", nullable: false),
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_cart_rule_id_cart", x => new { x.id_cart, x.id_cart_rule });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_product",
                schema: "eshop",
                columns: table => new
                {
                    id_cart = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_address_delivery = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_customization = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    quantity = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_product_id_cart", x => new { x.id_cart, x.id_product, x.id_product_attribute, x.id_customization, x.id_address_delivery });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    date_from = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_to = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    quantity = table.Column<long>(type: "bigint", nullable: false),
                    quantity_per_user = table.Column<long>(type: "bigint", nullable: false),
                    priority = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    partial_use = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    code = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    minimum_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    minimum_amount_tax = table.Column<short>(type: "smallint", nullable: false),
                    minimum_amount_currency = table.Column<long>(type: "bigint", nullable: false),
                    minimum_amount_shipping = table.Column<short>(type: "smallint", nullable: false),
                    country_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    carrier_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    group_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    cart_rule_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    product_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    shop_restriction = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    free_shipping = table.Column<short>(type: "smallint", nullable: false),
                    reduction_percent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    reduction_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    reduction_currency = table.Column<long>(type: "bigint", nullable: false),
                    reduction_product = table.Column<int>(type: "int", nullable: false),
                    reduction_exclude_special = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    gift_product = table.Column<long>(type: "bigint", nullable: false),
                    gift_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    highlight = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_id_cart_rule", x => x.id_cart_rule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_carrier_id_cart_rule", x => new { x.id_cart_rule, x.id_carrier });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_combination",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule_1 = table.Column<long>(type: "bigint", nullable: false),
                    id_cart_rule_2 = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_combination_id_cart_rule_1", x => new { x.id_cart_rule_1, x.id_cart_rule_2 });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_country",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_country = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_country_id_cart_rule", x => new { x.id_cart_rule, x.id_country });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_group",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_group_id_cart_rule", x => new { x.id_cart_rule, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_lang_id_cart_rule", x => new { x.id_cart_rule, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_product_rule = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product_rule_group = table.Column<long>(type: "bigint", nullable: false),
                    type = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_id_product_rule", x => x.id_product_rule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule_group",
                schema: "eshop",
                columns: table => new
                {
                    id_product_rule_group = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_group_id_product_rule_group", x => x.id_product_rule_group);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_product_rule_value",
                schema: "eshop",
                columns: table => new
                {
                    id_product_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_item = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_product_rule_value_id_product_rule", x => new { x.id_product_rule, x.id_item });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cart_rule_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cart_rule_shop_id_cart_rule", x => new { x.id_cart_rule, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_category",
                schema: "eshop",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_parent = table.Column<long>(type: "bigint", nullable: false),
                    id_shop_default = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    level_depth = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    nleft = table.Column<long>(type: "bigint", nullable: false),
                    nright = table.Column<long>(type: "bigint", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    redirect_type = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, defaultValue: "301")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_type_redirected = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false),
                    is_root_category = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_id_category", x => x.id_category);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_category_group",
                schema: "eshop",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_group_id_category", x => new { x.id_category, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_category_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    additional_description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_rewrite = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_lang_id_category", x => new { x.id_category, x.id_shop, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_category_product",
                schema: "eshop",
                columns: table => new
                {
                    id_category = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_product_id_category", x => new { x.id_category, x.id_product });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_category_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_category = table.Column<int>(type: "int", nullable: false),
                    id_shop = table.Column<int>(type: "int", nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_category_shop_id_category", x => new { x.id_category, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms",
                schema: "eshop",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cms_category = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    indexation = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_id_cms", x => x.id_cms);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_category",
                schema: "eshop",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_parent = table.Column<long>(type: "bigint", nullable: false),
                    level_depth = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    position = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_id_cms_category", x => x.id_cms_category);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_category_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_rewrite = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_lang_id_cms_category", x => new { x.id_cms_category, x.id_shop, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_category_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_cms_category = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_category_shop_id_cms_category", x => new { x.id_cms_category, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    meta_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    head_seo_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    content = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_rewrite = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_lang_id_cms", x => new { x.id_cms, x.id_shop, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_role",
                schema: "eshop",
                columns: table => new
                {
                    id_cms_role = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cms = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_role_id_cms_role", x => new { x.id_cms_role, x.id_cms });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_role_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_cms_role = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_role_lang_id_cms_role", x => new { x.id_cms_role, x.id_lang, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_cms_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_cms = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_cms_shop_id_cms", x => new { x.id_cms, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_configuration",
                schema: "eshop",
                columns: table => new
                {
                    id_configuration = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_id_configuration", x => x.id_configuration);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_configuration_kpi",
                schema: "eshop",
                columns: table => new
                {
                    id_configuration_kpi = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_kpi_id_configuration_kpi", x => x.id_configuration_kpi);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_configuration_kpi_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_configuration_kpi = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_kpi_lang_id_configuration_kpi", x => new { x.id_configuration_kpi, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_configuration_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_configuration = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_configuration_lang_id_configuration", x => new { x.id_configuration, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_connections",
                schema: "eshop",
                columns: table => new
                {
                    id_connections = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_guest = table.Column<long>(type: "bigint", nullable: false),
                    id_page = table.Column<long>(type: "bigint", nullable: false),
                    ip_address = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    http_referer = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_id_connections", x => x.id_connections);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_connections_page",
                schema: "eshop",
                columns: table => new
                {
                    id_connections = table.Column<long>(type: "bigint", nullable: false),
                    id_page = table.Column<long>(type: "bigint", nullable: false),
                    time_start = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    time_end = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_page_id_connections", x => new { x.id_connections, x.id_page, x.time_start });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_connections_source",
                schema: "eshop",
                columns: table => new
                {
                    id_connections_source = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_connections = table.Column<long>(type: "bigint", nullable: false),
                    http_referer = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    request_uri = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    keywords = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_connections_source_id_connections_source", x => x.id_connections_source);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_contact",
                schema: "eshop",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    customer_service = table.Column<short>(type: "smallint", nullable: false),
                    position = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_id_contact", x => x.id_contact);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_contact_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_lang_id_contact", x => new { x.id_contact, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_contact_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_contact = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_contact_shop_id_contact", x => new { x.id_contact, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_country",
                schema: "eshop",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_zone = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    iso_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    call_prefix = table.Column<int>(type: "int", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    contains_states = table.Column<short>(type: "smallint", nullable: false),
                    need_identification_number = table.Column<short>(type: "smallint", nullable: false),
                    need_zip_code = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    zip_code_format = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    display_tax_label = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_id_country", x => x.id_country);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_country_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_lang_id_country", x => new { x.id_country, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_country_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_country_shop_id_country", x => new { x.id_country, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_currency",
                schema: "eshop",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    iso_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false, defaultValue: "0")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    numeric_iso_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    precision = table.Column<int>(type: "int", nullable: false, defaultValue: 6),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    unofficial = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    modified = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_id_currency", x => x.id_currency);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_currency_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    symbol = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    pattern = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_lang_id_currency", x => new { x.id_currency, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_currency_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_currency_shop_id_currency", x => new { x.id_currency, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer",
                schema: "eshop",
                columns: table => new
                {
                    id_customer = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_gender = table.Column<long>(type: "bigint", nullable: false),
                    id_default_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_risk = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    company = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    siret = table.Column<string>(type: "varchar(14)", maxLength: 14, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ape = table.Column<string>(type: "varchar(6)", maxLength: 6, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    passwd = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    last_passwd_gen = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    birthday = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    newsletter = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ip_registration_newsletter = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    newsletter_date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    optin = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    website = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    outstanding_allow_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    show_public_prices = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    max_payment_days = table.Column<long>(type: "bigint", nullable: false, defaultValue: 60L),
                    secure_key = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, defaultValue: "-1")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    note = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    is_guest = table.Column<short>(type: "smallint", nullable: false),
                    deleted = table.Column<short>(type: "smallint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    reset_password_token = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    reset_password_validity = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    asp_net_user_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_id_customer", x => x.id_customer);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer_group",
                schema: "eshop",
                columns: table => new
                {
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_group_id_customer", x => new { x.id_customer, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer_message",
                schema: "eshop",
                columns: table => new
                {
                    id_customer_message = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_customer_thread = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    id_employee = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_product = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    message = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    file_name = table.Column<string>(type: "varchar(18)", maxLength: 18, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ip_address = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    user_agent = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    @private = table.Column<short>(name: "private", type: "smallint", nullable: false),
                    read = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_message_id_customer_message", x => x.id_customer_message);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer_message_sync_imap",
                schema: "eshop",
                columns: table => new
                {
                    md5_header = table.Column<byte[]>(type: "varbinary(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer_session",
                schema: "eshop",
                columns: table => new
                {
                    id_customer_session = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_customer = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    token = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_session_id_customer_session", x => x.id_customer_session);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customer_thread",
                schema: "eshop",
                columns: table => new
                {
                    id_customer_thread = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_contact = table.Column<long>(type: "bigint", nullable: false),
                    id_customer = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_order = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_product = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    status = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: false, defaultValue: "open")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    token = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customer_thread_id_customer_thread", x => x.id_customer_thread);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customization",
                schema: "eshop",
                columns: table => new
                {
                    id_customization = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_address_delivery = table.Column<long>(type: "bigint", nullable: false),
                    id_cart = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<int>(type: "int", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    quantity_refunded = table.Column<int>(type: "int", nullable: false),
                    quantity_returned = table.Column<int>(type: "int", nullable: false),
                    in_cart = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_id_customization", x => new { x.id_customization, x.id_cart, x.id_product, x.id_address_delivery });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customization_field",
                schema: "eshop",
                columns: table => new
                {
                    id_customization_field = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    type = table.Column<short>(type: "smallint", nullable: false),
                    required = table.Column<short>(type: "smallint", nullable: false),
                    is_module = table.Column<short>(type: "smallint", nullable: false),
                    is_deleted = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_field_id_customization_field", x => x.id_customization_field);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customization_field_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_customization_field = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customization_field_lang_id_customization_field", x => new { x.id_customization_field, x.id_lang, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_customized_data",
                schema: "eshop",
                columns: table => new
                {
                    id_customization = table.Column<long>(type: "bigint", nullable: false),
                    type = table.Column<short>(type: "smallint", nullable: false),
                    index = table.Column<int>(type: "int", nullable: false),
                    value = table.Column<string>(type: "varchar(1024)", maxLength: 1024, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_module = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_customized_data_id_customization", x => new { x.id_customization, x.type, x.index });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_date_range",
                schema: "eshop",
                columns: table => new
                {
                    id_date_range = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    time_start = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    time_end = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_date_range_id_date_range", x => x.id_date_range);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_delivery",
                schema: "eshop",
                columns: table => new
                {
                    id_delivery = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_range_price = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_range_weight = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_zone = table.Column<long>(type: "bigint", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_delivery_id_delivery", x => x.id_delivery);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_employee",
                schema: "eshop",
                columns: table => new
                {
                    id_employee = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_profile = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    passwd = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    last_passwd_gen = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    stats_date_from = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    stats_date_to = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_from = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_to = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    stats_compare_option = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    preselect_date_range = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bo_color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bo_theme = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bo_css = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    default_tab = table.Column<long>(type: "bigint", nullable: false),
                    bo_width = table.Column<long>(type: "bigint", nullable: false),
                    bo_menu = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    optin = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)"),
                    id_last_order = table.Column<long>(type: "bigint", nullable: false),
                    id_last_customer_message = table.Column<long>(type: "bigint", nullable: false),
                    id_last_customer = table.Column<long>(type: "bigint", nullable: false),
                    last_connection_date = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    reset_password_token = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    reset_password_validity = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    has_enabled_gravatar = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_id_employee", x => x.id_employee);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_employee_session",
                schema: "eshop",
                columns: table => new
                {
                    id_employee_session = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_employee = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    token = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_session_id_employee_session", x => x.id_employee_session);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_employee_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_employee_shop_id_employee", x => new { x.id_employee, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature",
                schema: "eshop",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    position = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_id_feature", x => x.id_feature);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_flag",
                schema: "eshop",
                columns: table => new
                {
                    id_feature_flag = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    type = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, defaultValue: "env,dotenv,db")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    state = table.Column<short>(type: "smallint", nullable: false),
                    label_wording = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    label_domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description_wording = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description_domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    stability = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, defaultValue: "beta")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_flag_id_feature_flag", x => x.id_feature_flag);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_lang_id_feature", x => new { x.id_feature, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_product",
                schema: "eshop",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_feature_value = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_product_id_feature", x => new { x.id_feature, x.id_product, x.id_feature_value });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_feature = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_shop_id_feature", x => new { x.id_feature, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_value",
                schema: "eshop",
                columns: table => new
                {
                    id_feature_value = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_feature = table.Column<long>(type: "bigint", nullable: false),
                    custom = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)"),
                    position = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_value_id_feature_value", x => x.id_feature_value);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_feature_value_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_feature_value = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    value = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_feature_value_lang_id_feature_value", x => new { x.id_feature_value, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_gender",
                schema: "eshop",
                columns: table => new
                {
                    id_gender = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    type = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_gender_id_gender", x => x.id_gender);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_gender_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_gender = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_gender_lang_id_gender", x => new { x.id_gender, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_group",
                schema: "eshop",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    reduction = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    price_display_method = table.Column<short>(type: "smallint", nullable: false),
                    show_prices = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_id_group", x => x.id_group);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_group_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_lang_id_group", x => new { x.id_group, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_group_reduction",
                schema: "eshop",
                columns: table => new
                {
                    id_group_reduction = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    id_category = table.Column<long>(type: "bigint", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(5,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_reduction_id_group_reduction", x => x.id_group_reduction);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_group_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_group_shop_id_group", x => new { x.id_group, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_guest",
                schema: "eshop",
                columns: table => new
                {
                    id_guest = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_operating_system = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_web_browser = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    javascript = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0),
                    screen_resolution_x = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    screen_resolution_y = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    screen_color = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)"),
                    sun_java = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    adobe_flash = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    adobe_director = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    apple_quicktime = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    real_player = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    windows_media = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    accept_language = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mobile_theme = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_guest_id_guest", x => x.id_guest);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_hook",
                schema: "eshop",
                columns: table => new
                {
                    id_hook = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    position = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_id_hook", x => x.id_hook);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_hook_alias",
                schema: "eshop",
                columns: table => new
                {
                    id_hook_alias = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    alias = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_alias_id_hook_alias", x => x.id_hook_alias);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_hook_module",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_hook = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_module_id_module", x => new { x.id_module, x.id_hook, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_hook_module_exceptions",
                schema: "eshop",
                columns: table => new
                {
                    id_hook_module_exceptions = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_hook = table.Column<long>(type: "bigint", nullable: false),
                    file_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_hook_module_exceptions_id_hook_module_exceptions", x => x.id_hook_module_exceptions);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_image",
                schema: "eshop",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false),
                    cover = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_id_image", x => x.id_image);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_image_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    legend = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_lang_id_image", x => new { x.id_image, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_image_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_image = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    cover = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_shop_id_image", x => new { x.id_image, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_image_type",
                schema: "eshop",
                columns: table => new
                {
                    id_image_type = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    width = table.Column<long>(type: "bigint", nullable: false),
                    height = table.Column<long>(type: "bigint", nullable: false),
                    products = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    categories = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    manufacturers = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    suppliers = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    stores = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    theme_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_image_type_id_image_type", x => x.id_image_type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_import_match",
                schema: "eshop",
                columns: table => new
                {
                    id_import_match = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    match = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    skip = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_import_match_id_import_match", x => x.id_import_match);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_lang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<short>(type: "smallint", nullable: false),
                    iso_code = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    language_code = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    locale = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_format_lite = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_format_full = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    is_rtl = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_lang_id_lang", x => x.id_lang);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_lang_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_lang = table.Column<int>(type: "int", nullable: false),
                    id_shop = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_lang_shop_id_lang", x => new { x.id_lang, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_log",
                schema: "eshop",
                columns: table => new
                {
                    id_log = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    severity = table.Column<short>(type: "smallint", nullable: false),
                    error_code = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    message = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    object_type = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    object_id = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_lang = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    in_all_shops = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_log_id_log", x => x.id_log);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_mail",
                schema: "eshop",
                columns: table => new
                {
                    id_mail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    recipient = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    template = table.Column<string>(type: "varchar(62)", maxLength: 62, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    subject = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_mail_id_mail", x => x.id_mail);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer",
                schema: "eshop",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    active = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_id_manufacturer", x => x.id_manufacturer);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    short_description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_lang_id_manufacturer", x => new { x.id_manufacturer, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_manufacturer_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_manufacturer = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_manufacturer_shop_id_manufacturer", x => new { x.id_manufacturer, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_memcached_servers",
                schema: "eshop",
                columns: table => new
                {
                    id_memcached_server = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ip = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    port = table.Column<long>(type: "bigint", nullable: false),
                    weight = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_memcached_servers_id_memcached_server", x => x.id_memcached_server);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_message",
                schema: "eshop",
                columns: table => new
                {
                    id_message = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_cart = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    message = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    @private = table.Column<byte>(name: "private", type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_message_id_message", x => x.id_message);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_message_readed",
                schema: "eshop",
                columns: table => new
                {
                    id_message = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_message_readed_id_message", x => new { x.id_message, x.id_employee });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_meta",
                schema: "eshop",
                columns: table => new
                {
                    id_meta = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    page = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    configurable = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_meta_id_meta", x => x.id_meta);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_meta_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_meta = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    url_rewrite = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_meta_lang_id_meta", x => new { x.id_meta, x.id_shop, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    version = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_id_module", x => x.id_module);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_access",
                schema: "eshop",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "bigint", nullable: false),
                    id_authorization_role = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_access_id_profile", x => new { x.id_profile, x.id_authorization_role });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_reference = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_carrier_id_module", x => new { x.id_module, x.id_shop, x.id_reference });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_country",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_country = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_country_id_module", x => new { x.id_module, x.id_shop, x.id_country });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_currency",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_currency = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_currency_id_module", x => new { x.id_module, x.id_shop, x.id_currency });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_group",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_group = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_group_id_module", x => new { x.id_module, x.id_shop, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_history",
                schema: "eshop",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_employee = table.Column<int>(type: "int", nullable: false),
                    id_module = table.Column<int>(type: "int", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_history_id", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_preference",
                schema: "eshop",
                columns: table => new
                {
                    id_module_preference = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_employee = table.Column<int>(type: "int", nullable: false),
                    module = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    interest = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)"),
                    favorite = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_preference_id_module_preference", x => x.id_module_preference);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_module_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_module = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    enable_device = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)7)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_module_shop_id_module", x => new { x.id_module, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_mutation",
                schema: "eshop",
                columns: table => new
                {
                    id_mutation = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    mutation_table = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mutation_row_id = table.Column<long>(type: "bigint", nullable: false),
                    mutation_action = table.Column<string>(type: "varchar(6)", maxLength: 6, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mutator_type = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mutator_identifier = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mutation_details = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_mutation_id_mutation", x => x.id_mutation);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_operating_system",
                schema: "eshop",
                columns: table => new
                {
                    id_operating_system = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_operating_system_id_operating_system", x => x.id_operating_system);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_order_carrier = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_order_invoice = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    tracking_number = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_carrier_id_order_carrier", x => x.id_order_carrier);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_cart_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_order_cart_rule = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    id_cart_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_order_invoice = table.Column<long>(type: "bigint", nullable: true, defaultValue: 0L),
                    name = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    value_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    free_shipping = table.Column<short>(type: "smallint", nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_cart_rule_id_order_cart_rule", x => x.id_order_cart_rule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_detail",
                schema: "eshop",
                columns: table => new
                {
                    id_order_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    id_order_invoice = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: true, defaultValue: 0L),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    product_attribute_id = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_customization = table.Column<long>(type: "bigint", nullable: true, defaultValue: 0L),
                    product_name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_quantity = table.Column<long>(type: "bigint", nullable: false),
                    product_quantity_in_stock = table.Column<int>(type: "int", nullable: false),
                    product_quantity_refunded = table.Column<long>(type: "bigint", nullable: false),
                    product_quantity_return = table.Column<long>(type: "bigint", nullable: false),
                    product_quantity_reinjected = table.Column<long>(type: "bigint", nullable: false),
                    product_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_percent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    reduction_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_amount_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_amount_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    group_reduction = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    product_quantity_discount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    product_ean13 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_isbn = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_upc = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_mpn = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_supplier_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: true, defaultValue: 0L),
                    tax_computation_method = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    tax_name = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tax_rate = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    ecotax_tax_rate = table.Column<decimal>(type: "decimal(5,3)", nullable: false),
                    discount_quantity_applied = table.Column<short>(type: "smallint", nullable: false),
                    download_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    download_nb = table.Column<long>(type: "bigint", nullable: true, defaultValue: 0L),
                    download_deadline = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_detail_tax",
                schema: "eshop",
                columns: table => new
                {
                    id_order_detail = table.Column<int>(type: "int", nullable: false),
                    id_tax = table.Column<int>(type: "int", nullable: false),
                    unit_amount = table.Column<decimal>(type: "decimal(16,6)", nullable: false),
                    total_amount = table.Column<decimal>(type: "decimal(16,6)", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_history",
                schema: "eshop",
                columns: table => new
                {
                    id_order_history = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    id_order_state = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_history_id_order_history", x => x.id_order_history);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice",
                schema: "eshop",
                columns: table => new
                {
                    id_order_invoice = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_order = table.Column<int>(type: "int", nullable: false),
                    number = table.Column<int>(type: "int", nullable: false),
                    delivery_number = table.Column<int>(type: "int", nullable: false),
                    delivery_date = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    total_discount_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_discount_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_paid_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_products_wt = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_shipping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shipping_tax_computation_method = table.Column<long>(type: "bigint", nullable: false),
                    total_wrapping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    total_wrapping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shop_address = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    note = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_invoice_id_order_invoice", x => x.id_order_invoice);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice_payment",
                schema: "eshop",
                columns: table => new
                {
                    id_order_invoice = table.Column<long>(type: "bigint", nullable: false),
                    id_order_payment = table.Column<long>(type: "bigint", nullable: false),
                    id_order = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_invoice_payment_id_order_invoice", x => new { x.id_order_invoice, x.id_order_payment });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_invoice_tax",
                schema: "eshop",
                columns: table => new
                {
                    id_order_invoice = table.Column<int>(type: "int", nullable: false),
                    type = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_tax = table.Column<int>(type: "int", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(10,6)", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_message",
                schema: "eshop",
                columns: table => new
                {
                    id_order_message = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_message_id_order_message", x => x.id_order_message);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_message_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_order_message = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    message = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_message_lang_id_order_message", x => new { x.id_order_message, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_payment",
                schema: "eshop",
                columns: table => new
                {
                    id_order_payment = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    order_reference = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    payment_method = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    transaction_id = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    card_number = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    card_brand = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    card_expiration = table.Column<string>(type: "char(7)", fixedLength: true, maxLength: 7, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    card_holder = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    id_employee = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_payment_id_order_payment", x => x.id_order_payment);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_return",
                schema: "eshop",
                columns: table => new
                {
                    id_order_return = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    state = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    question = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_id_order_return", x => x.id_order_return);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_return_detail",
                schema: "eshop",
                columns: table => new
                {
                    id_order_return = table.Column<long>(type: "bigint", nullable: false),
                    id_order_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_customization = table.Column<long>(type: "bigint", nullable: false),
                    product_quantity = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_detail_id_order_return", x => new { x.id_order_return, x.id_order_detail, x.id_customization });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_return_state",
                schema: "eshop",
                columns: table => new
                {
                    id_order_return_state = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_state_id_order_return_state", x => x.id_order_return_state);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_return_state_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_order_return_state = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_return_state_lang_id_order_return_state", x => new { x.id_order_return_state, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_slip",
                schema: "eshop",
                columns: table => new
                {
                    id_order_slip = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_order = table.Column<long>(type: "bigint", nullable: false),
                    total_products_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_products_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_shipping_tax_excl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    total_shipping_tax_incl = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    shipping_cost = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    shipping_cost_amount = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    partial = table.Column<short>(type: "smallint", nullable: false),
                    order_slip_type = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_slip_id_order_slip", x => x.id_order_slip);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_slip_detail",
                schema: "eshop",
                columns: table => new
                {
                    id_order_slip = table.Column<long>(type: "bigint", nullable: false),
                    id_order_detail = table.Column<long>(type: "bigint", nullable: false),
                    product_quantity = table.Column<long>(type: "bigint", nullable: false),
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_state",
                schema: "eshop",
                columns: table => new
                {
                    id_order_state = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    invoice = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValue: (byte)0),
                    send_email = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    module_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    unremovable = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    hidden = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    logable = table.Column<short>(type: "smallint", nullable: false),
                    delivery = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    shipped = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    paid = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    pdf_invoice = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    pdf_delivery = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_state_id_order_state", x => x.id_order_state);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_order_state_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_order_state = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    template = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_order_state_lang_id_order_state", x => new { x.id_order_state, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_orders",
                schema: "eshop",
                columns: table => new
                {
                    id_order = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    reference = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_cart = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_address_delivery = table.Column<long>(type: "bigint", nullable: false),
                    id_address_invoice = table.Column<long>(type: "bigint", nullable: false),
                    current_state = table.Column<long>(type: "bigint", nullable: false),
                    secure_key = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, defaultValue: "-1")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    payment = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    conversion_rate = table.Column<decimal>(type: "decimal(13,6)", nullable: false, defaultValue: 1.000000m),
                    module = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    recyclable = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    gift = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    gift_message = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mobile_theme = table.Column<short>(type: "smallint", nullable: false),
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
                    round_mode = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)2),
                    round_type = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    invoice_number = table.Column<long>(type: "bigint", nullable: false),
                    delivery_number = table.Column<long>(type: "bigint", nullable: false),
                    invoice_date = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    delivery_date = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    valid = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    note = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    session_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    gw_session_id = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_orders_id_order", x => x.id_order);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_pack",
                schema: "eshop",
                columns: table => new
                {
                    id_product_pack = table.Column<long>(type: "bigint", nullable: false),
                    id_product_item = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute_item = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_pack_id_product_pack", x => new { x.id_product_pack, x.id_product_item, x.id_product_attribute_item });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_page",
                schema: "eshop",
                columns: table => new
                {
                    id_page = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_page_type = table.Column<long>(type: "bigint", nullable: false),
                    id_object = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_id_page", x => x.id_page);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_page_type",
                schema: "eshop",
                columns: table => new
                {
                    id_page_type = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_type_id_page_type", x => x.id_page_type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_page_viewed",
                schema: "eshop",
                columns: table => new
                {
                    id_page = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_date_range = table.Column<long>(type: "bigint", nullable: false),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    counter = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_page_viewed_id_page", x => new { x.id_page, x.id_date_range, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_supplier = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_manufacturer = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_category_default = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_shop_default = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: false),
                    on_sale = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    online_only = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ean13 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    isbn = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    upc = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mpn = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    minimal_quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "smallint", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unity = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    unit_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_ratio = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    additional_shipping_cost = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    supplier_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    location = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    width = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    height = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    depth = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    out_of_stock = table.Column<long>(type: "bigint", nullable: false, defaultValue: 2L),
                    additional_delivery_times = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    quantity_discount = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0),
                    customizable = table.Column<short>(type: "smallint", nullable: false),
                    uploadable_files = table.Column<short>(type: "smallint", nullable: false),
                    text_fields = table.Column<short>(type: "smallint", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    redirect_type = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: false, defaultValue: "default")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_type_redirected = table.Column<long>(type: "bigint", nullable: false),
                    available_for_order = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    available_date = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    show_condition = table.Column<short>(type: "smallint", nullable: false),
                    condition = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false, defaultValue: "new")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    show_price = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    indexed = table.Column<short>(type: "smallint", nullable: false),
                    visibility = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false, defaultValue: "both")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cache_is_pack = table.Column<short>(type: "smallint", nullable: false),
                    cache_has_attachments = table.Column<short>(type: "smallint", nullable: false),
                    is_virtual = table.Column<short>(type: "smallint", nullable: false),
                    cache_default_attribute = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    advanced_stock_management = table.Column<short>(type: "smallint", nullable: false),
                    pack_stock_type = table.Column<long>(type: "bigint", nullable: false, defaultValue: 3L),
                    state = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    product_type = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_id_product", x => x.id_product);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attachment",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_attachment = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attachment_id_product", x => new { x.id_product, x.id_attachment });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute",
                schema: "eshop",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    supplier_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ean13 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    isbn = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    upc = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mpn = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_impact = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    default_on = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)"),
                    minimal_quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "smallint", nullable: false),
                    available_date = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_id_product_attribute", x => x.id_product_attribute);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_combination",
                schema: "eshop",
                columns: table => new
                {
                    id_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_combination_id_attribute", x => new { x.id_attribute, x.id_product_attribute });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_image",
                schema: "eshop",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_image = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_image_id_product_attribute", x => new { x.id_product_attribute, x.id_image });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    available_now = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    available_later = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_lang_id_product_attribute", x => new { x.id_product_attribute, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_attribute_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    weight = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_impact = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    default_on = table.Column<byte>(type: "tinyint unsigned", nullable: true, defaultValueSql: "(NULL)"),
                    minimal_quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "smallint", nullable: false),
                    available_date = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_attribute_shop_id_product_attribute", x => new { x.id_product_attribute, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_carrier_reference = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_carrier_id_product", x => new { x.id_product, x.id_carrier_reference, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_country_tax",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<int>(type: "int", nullable: false),
                    id_country = table.Column<int>(type: "int", nullable: false),
                    id_tax = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_country_tax_id_product", x => new { x.id_product, x.id_country });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_download",
                schema: "eshop",
                columns: table => new
                {
                    id_product_download = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    display_filename = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    filename = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_expiration = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    nb_days_accessible = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    nb_downloadable = table.Column<long>(type: "bigint", nullable: true, defaultValue: 1L),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    is_shareable = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_download_id_product_download", x => x.id_product_download);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_group_reduction_cache",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(5,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_group_reduction_cache_id_product", x => new { x.id_product, x.id_group });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description_short = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_rewrite = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_title = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    available_now = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    available_later = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    delivery_in_stock = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    delivery_out_stock = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_lang_id_product", x => new { x.id_product, x.id_shop, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_sale",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<long>(type: "bigint", nullable: false),
                    sale_nbr = table.Column<long>(type: "bigint", nullable: false),
                    date_upd = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_sale_id_product", x => x.id_product);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_category_default = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: false),
                    on_sale = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    online_only = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ecotax = table.Column<decimal>(type: "decimal(17,6)", nullable: false),
                    minimal_quantity = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    low_stock_threshold = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    low_stock_alert = table.Column<short>(type: "smallint", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    wholesale_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unity = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    unit_price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    unit_price_ratio = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    additional_shipping_cost = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    customizable = table.Column<short>(type: "smallint", nullable: false),
                    uploadable_files = table.Column<short>(type: "smallint", nullable: false),
                    text_fields = table.Column<short>(type: "smallint", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    redirect_type = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: false, defaultValue: "default")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_type_redirected = table.Column<long>(type: "bigint", nullable: false),
                    available_for_order = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    available_date = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(NULL)"),
                    show_condition = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    condition = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false, defaultValue: "new")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    show_price = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    indexed = table.Column<short>(type: "smallint", nullable: false),
                    visibility = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false, defaultValue: "both")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cache_default_attribute = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    advanced_stock_management = table.Column<short>(type: "smallint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    pack_stock_type = table.Column<long>(type: "bigint", nullable: false, defaultValue: 3L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_shop_id_product", x => new { x.id_product, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_supplier",
                schema: "eshop",
                columns: table => new
                {
                    id_product_supplier = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_supplier = table.Column<long>(type: "bigint", nullable: false),
                    product_supplier_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product_supplier_price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_supplier_id_product_supplier", x => x.id_product_supplier);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_product_tag",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_tag = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_product_tag_id_product", x => new { x.id_product, x.id_tag });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_profile",
                schema: "eshop",
                columns: table => new
                {
                    id_profile = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_profile_id_profile", x => x.id_profile);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_profile_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_profile = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_profile_lang_id_profile", x => new { x.id_profile, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_quick_access",
                schema: "eshop",
                columns: table => new
                {
                    id_quick_access = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    new_window = table.Column<short>(type: "smallint", nullable: false),
                    link = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_quick_access_id_quick_access", x => x.id_quick_access);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_quick_access_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_quick_access = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_quick_access_lang_id_quick_access", x => new { x.id_quick_access, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_range_price",
                schema: "eshop",
                columns: table => new
                {
                    id_range_price = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    delimiter1 = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    delimiter2 = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_range_price_id_range_price", x => x.id_range_price);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_range_weight",
                schema: "eshop",
                columns: table => new
                {
                    id_range_weight = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    delimiter1 = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    delimiter2 = table.Column<decimal>(type: "decimal(20,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_range_weight_id_range_weight", x => x.id_range_weight);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_request_sql",
                schema: "eshop",
                columns: table => new
                {
                    id_request_sql = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sql = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_request_sql_id_request_sql", x => x.id_request_sql);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_required_field",
                schema: "eshop",
                columns: table => new
                {
                    id_required_field = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    object_name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    field_name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_required_field_id_required_field", x => x.id_required_field);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_risk",
                schema: "eshop",
                columns: table => new
                {
                    id_risk = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    percent = table.Column<short>(type: "smallint", nullable: false),
                    color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_risk_id_risk", x => x.id_risk);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_risk_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_risk = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_risk_lang_id_risk", x => new { x.id_risk, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_search_engine",
                schema: "eshop",
                columns: table => new
                {
                    id_search_engine = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    server = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    getvar = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_engine_id_search_engine", x => x.id_search_engine);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_search_index",
                schema: "eshop",
                columns: table => new
                {
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_word = table.Column<long>(type: "bigint", nullable: false),
                    weight = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_index_id_word", x => new { x.id_word, x.id_product });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_search_word",
                schema: "eshop",
                columns: table => new
                {
                    id_word = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    word = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_search_word_id_word", x => x.id_word);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_shop = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop_group = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    color = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_category = table.Column<int>(type: "int", nullable: false),
                    theme_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<short>(type: "smallint", nullable: false),
                    deleted = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_id_shop", x => x.id_shop);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_shop_group",
                schema: "eshop",
                columns: table => new
                {
                    id_shop_group = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    color = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    share_customer = table.Column<short>(type: "smallint", nullable: false),
                    share_order = table.Column<short>(type: "smallint", nullable: false),
                    share_stock = table.Column<short>(type: "smallint", nullable: false),
                    active = table.Column<short>(type: "smallint", nullable: false),
                    deleted = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_group_id_shop_group", x => x.id_shop_group);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_shop_url",
                schema: "eshop",
                columns: table => new
                {
                    id_shop_url = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    domain_ssl = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    physical_uri = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    virtual_uri = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    main = table.Column<short>(type: "smallint", nullable: false),
                    active = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_shop_url_id_shop_url", x => x.id_shop_url);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_smarty_cache",
                schema: "eshop",
                columns: table => new
                {
                    id_smarty_cache = table.Column<string>(type: "char(40)", fixedLength: true, maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "char(40)", fixedLength: true, maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cache_id = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    modified = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    content = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_cache_id_smarty_cache", x => x.id_smarty_cache);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_smarty_last_flush",
                schema: "eshop",
                columns: table => new
                {
                    type = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    last_flush = table.Column<DateTime>(type: "datetime(6)", precision: 0, nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_last_flush_type", x => x.type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_smarty_lazy_cache",
                schema: "eshop",
                columns: table => new
                {
                    template_hash = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cache_id = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    compile_id = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    filepath = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    last_update = table.Column<DateTime>(type: "datetime(6)", precision: 0, nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_smarty_lazy_cache_template_hash", x => new { x.template_hash, x.cache_id, x.compile_id });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_specific_price",
                schema: "eshop",
                columns: table => new
                {
                    id_specific_price = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_specific_price_rule = table.Column<long>(type: "bigint", nullable: false),
                    id_cart = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    id_customer = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    from_quantity = table.Column<int>(type: "int", nullable: false),
                    reduction = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    reduction_type = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    from = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    to = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_id_specific_price", x => x.id_specific_price);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_priority",
                schema: "eshop",
                columns: table => new
                {
                    id_specific_price_priority = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<int>(type: "int", nullable: false),
                    priority = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_priority_id_specific_price_priority", x => new { x.id_specific_price_priority, x.id_product });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_specific_price_rule = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_shop = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    from_quantity = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValueSql: "(NULL)"),
                    reduction = table.Column<decimal>(type: "decimal(20,6)", nullable: false),
                    reduction_tax = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    reduction_type = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    from = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    to = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_specific_price_rule_id_specific_price_rule", x => x.id_specific_price_rule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule_condition",
                schema: "eshop",
                columns: table => new
                {
                    id_specific_price_rule_condition = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_specific_price_rule_condition_group = table.Column<long>(type: "bigint", nullable: false),
                    type = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rule_condition_id_specific_price_rule_condition", x => x.id_specific_price_rule_condition);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_specific_price_rule_condition_group",
                schema: "eshop",
                columns: table => new
                {
                    id_specific_price_rule_condition_group = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_specific_price_rule = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rule_condition_group_id_specific_price_rule_condition_group", x => new { x.id_specific_price_rule_condition_group, x.id_specific_price_rule });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_state",
                schema: "eshop",
                columns: table => new
                {
                    id_state = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_zone = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    iso_code = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tax_behavior = table.Column<short>(type: "smallint", nullable: false),
                    active = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_state_id_state", x => x.id_state);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_stock",
                schema: "eshop",
                columns: table => new
                {
                    id_stock = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ean13 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    isbn = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    upc = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mpn = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    physical_quantity = table.Column<long>(type: "bigint", nullable: false),
                    usable_quantity = table.Column<long>(type: "bigint", nullable: false),
                    price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_id_stock", x => x.id_stock);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_stock_available",
                schema: "eshop",
                columns: table => new
                {
                    id_stock_available = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_shop_group = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    physical_quantity = table.Column<int>(type: "int", nullable: false),
                    reserved_quantity = table.Column<int>(type: "int", nullable: false),
                    depends_on_stock = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    out_of_stock = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    location = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_available_id_stock_available", x => x.id_stock_available);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt",
                schema: "eshop",
                columns: table => new
                {
                    id_stock_mvt = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_stock = table.Column<int>(type: "int", nullable: false),
                    id_order = table.Column<int>(type: "int", nullable: true, defaultValueSql: "(NULL)"),
                    id_supply_order = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    id_stock_mvt_reason = table.Column<int>(type: "int", nullable: false),
                    id_employee = table.Column<int>(type: "int", nullable: false),
                    employee_lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    employee_firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    physical_quantity = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    sign = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    last_wa = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    current_wa = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    referer = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_id_stock_mvt", x => x.id_stock_mvt);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt_reason",
                schema: "eshop",
                columns: table => new
                {
                    id_stock_mvt_reason = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    sign = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_reason_id_stock_mvt_reason", x => x.id_stock_mvt_reason);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_stock_mvt_reason_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_stock_mvt_reason = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_stock_mvt_reason_lang_id_stock_mvt_reason", x => new { x.id_stock_mvt_reason, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_store",
                schema: "eshop",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_country = table.Column<long>(type: "bigint", nullable: false),
                    id_state = table.Column<long>(type: "bigint", nullable: true, defaultValueSql: "(NULL)"),
                    city = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    postcode = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    latitude = table.Column<decimal>(type: "decimal(13,8)", nullable: true, defaultValueSql: "(NULL)"),
                    longitude = table.Column<decimal>(type: "decimal(13,8)", nullable: true, defaultValueSql: "(NULL)"),
                    phone = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fax = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_id_store", x => x.id_store);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_store_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    address1 = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    address2 = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hours = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    note = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_lang_id_store", x => new { x.id_store, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_store_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_store = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_store_shop_id_store", x => new { x.id_store, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supplier",
                schema: "eshop",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    active = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_id_supplier", x => x.id_supplier);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supplier_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    meta_description = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_lang_id_supplier", x => new { x.id_supplier, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supplier_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_supplier = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supplier_shop_id_supplier", x => new { x.id_supplier, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_supplier = table.Column<long>(type: "bigint", nullable: false),
                    supplier_name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false),
                    id_supply_order_state = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_ref_currency = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_delivery_expected = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: true, defaultValueSql: "(NULL)"),
                    total_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_with_discount_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_tax = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    total_ti = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    discount_value_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    is_template = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_id_supply_order", x => x.id_supply_order);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_detail",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order_detail = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_supply_order = table.Column<long>(type: "bigint", nullable: false),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    supplier_reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ean13 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    isbn = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    upc = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mpn = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    exchange_rate = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    unit_price_te = table.Column<decimal>(type: "decimal(20,6)", nullable: true, defaultValue: 0.000000m),
                    quantity_expected = table.Column<long>(type: "bigint", nullable: false),
                    quantity_received = table.Column<long>(type: "bigint", nullable: false),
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_history",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order_history = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_supply_order = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    employee_lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    employee_firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_state = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_supply_order_history_id_supply_order_history", x => x.id_supply_order_history);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_receipt_history",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order_receipt_history = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_supply_order_detail = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    employee_lastname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    employee_firstname = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValue: "")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_supply_order_state = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<long>(type: "bigint", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_receipt_history_id_supply_order_receipt_history", x => x.id_supply_order_receipt_history);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_state",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order_state = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    delivery_note = table.Column<short>(type: "smallint", nullable: false),
                    editable = table.Column<short>(type: "smallint", nullable: false),
                    receipt_state = table.Column<short>(type: "smallint", nullable: false),
                    pending_receipt = table.Column<short>(type: "smallint", nullable: false),
                    enclosed = table.Column<short>(type: "smallint", nullable: false),
                    color = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_order_state_id_supply_order_state", x => x.id_supply_order_state);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_supply_order_state_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_supply_order_state = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_order_state_lang_id_supply_order_state", x => new { x.id_supply_order_state, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tab",
                schema: "eshop",
                columns: table => new
                {
                    id_tab = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_parent = table.Column<int>(type: "int", nullable: false),
                    position = table.Column<int>(type: "int", nullable: false),
                    module = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    class_name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    route_name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<short>(type: "smallint", nullable: false),
                    enabled = table.Column<short>(type: "smallint", nullable: false),
                    icon = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    wording = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    wording_domain = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_id_tab", x => x.id_tab);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tab_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_tab = table.Column<int>(type: "int", nullable: false),
                    id_lang = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_lang_id_tab", x => new { x.id_tab, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tab_module_preference",
                schema: "eshop",
                columns: table => new
                {
                    id_tab_module_preference = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_employee = table.Column<int>(type: "int", nullable: false),
                    id_tab = table.Column<int>(type: "int", nullable: false),
                    module = table.Column<string>(type: "varchar(191)", maxLength: 191, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tab_module_preference_id_tab_module_preference", x => x.id_tab_module_preference);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tag",
                schema: "eshop",
                columns: table => new
                {
                    id_tag = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tag_id_tag", x => x.id_tag);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tag_count",
                schema: "eshop",
                columns: table => new
                {
                    id_group = table.Column<long>(type: "bigint", nullable: false),
                    id_tag = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    counter = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tag_count_id_group", x => new { x.id_group, x.id_tag });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tax",
                schema: "eshop",
                columns: table => new
                {
                    id_tax = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    rate = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false, defaultValue: (byte)1),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_id_tax", x => x.id_tax);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tax_lang",
                schema: "eshop",
                columns: table => new
                {
                    id_tax = table.Column<long>(type: "bigint", nullable: false),
                    id_lang = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_lang_id_tax", x => new { x.id_tax, x.id_lang });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tax_rule",
                schema: "eshop",
                columns: table => new
                {
                    id_tax_rule = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_tax_rules_group = table.Column<int>(type: "int", nullable: false),
                    id_country = table.Column<int>(type: "int", nullable: false),
                    id_state = table.Column<int>(type: "int", nullable: false),
                    zipcode_from = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    zipcode_to = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_tax = table.Column<int>(type: "int", nullable: false),
                    behavior = table.Column<int>(type: "int", nullable: false),
                    description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rule_id_tax_rule", x => x.id_tax_rule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tax_rules_group",
                schema: "eshop",
                columns: table => new
                {
                    id_tax_rules_group = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<int>(type: "int", nullable: false),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    date_add = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false),
                    date_upd = table.Column<DateTime>(type: "datetime(0)", precision: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rules_group_id_tax_rules_group", x => x.id_tax_rules_group);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_tax_rules_group_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_tax_rules_group = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_tax_rules_group_shop_id_tax_rules_group", x => new { x.id_tax_rules_group, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_timezone",
                schema: "eshop",
                columns: table => new
                {
                    id_timezone = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_timezone_id_timezone", x => x.id_timezone);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_translation",
                schema: "eshop",
                columns: table => new
                {
                    id_translation = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_lang = table.Column<int>(type: "int", nullable: false),
                    key = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    translation = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    domain = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    theme = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_translation_id_translation", x => x.id_translation);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_warehouse",
                schema: "eshop",
                columns: table => new
                {
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_currency = table.Column<long>(type: "bigint", nullable: false),
                    id_address = table.Column<long>(type: "bigint", nullable: false),
                    id_employee = table.Column<long>(type: "bigint", nullable: false),
                    reference = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    management_type = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false, defaultValue: "WA")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    deleted = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_id_warehouse", x => x.id_warehouse);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_carrier",
                schema: "eshop",
                columns: table => new
                {
                    id_carrier = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_carrier_id_warehouse", x => new { x.id_warehouse, x.id_carrier });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_product_location",
                schema: "eshop",
                columns: table => new
                {
                    id_warehouse_product_location = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_product = table.Column<long>(type: "bigint", nullable: false),
                    id_product_attribute = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false),
                    location = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warehouse_product_location_id_warehouse_product_location", x => x.id_warehouse_product_location);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_warehouse_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_shop = table.Column<long>(type: "bigint", nullable: false),
                    id_warehouse = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_warehouse_shop_id_warehouse", x => new { x.id_warehouse, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_web_browser",
                schema: "eshop",
                columns: table => new
                {
                    id_web_browser = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_web_browser_id_web_browser", x => x.id_web_browser);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_webservice_account",
                schema: "eshop",
                columns: table => new
                {
                    id_webservice_account = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    key = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    class_name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "WebserviceRequest")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    is_module = table.Column<short>(type: "smallint", nullable: false),
                    module_name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true, defaultValueSql: "(NULL)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_account_id_webservice_account", x => x.id_webservice_account);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_webservice_account_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_webservice_account = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_account_shop_id_webservice_account", x => new { x.id_webservice_account, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_webservice_permission",
                schema: "eshop",
                columns: table => new
                {
                    id_webservice_permission = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    resource = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    method = table.Column<string>(type: "varchar(6)", maxLength: 6, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_webservice_account = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_webservice_permission_id_webservice_permission", x => x.id_webservice_permission);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_zone",
                schema: "eshop",
                columns: table => new
                {
                    id_zone = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    active = table.Column<byte>(type: "tinyint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_zone_id_zone", x => x.id_zone);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop_zone_shop",
                schema: "eshop",
                columns: table => new
                {
                    id_zone = table.Column<long>(type: "bigint", nullable: false),
                    id_shop = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop_zone_shop_id_zone", x => new { x.id_zone, x.id_shop });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop.eshop_image_data",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    id_image = table.Column<long>(type: "bigint", nullable: false),
                    data = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eshop.eshop_session_user",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SessionId = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eshop.eshop_session_user", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "([NormalizedName] IS NOT NULL)");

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
                filter: "([NormalizedUserName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IDX_564352A15FCA037F",
                schema: "eshop",
                table: "eshop_access",
                column: "id_profile");

            migrationBuilder.CreateIndex(
                name: "IDX_564352A18C6DE0E5",
                schema: "eshop",
                table: "eshop_access",
                column: "id_authorization_role");

            migrationBuilder.CreateIndex(
                name: "address_customer",
                schema: "eshop",
                table: "eshop_address",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_country",
                schema: "eshop",
                table: "eshop_address",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "id_manufacturer",
                schema: "eshop",
                table: "eshop_address",
                column: "id_manufacturer");

            migrationBuilder.CreateIndex(
                name: "id_state",
                schema: "eshop",
                table: "eshop_address",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "id_supplier",
                schema: "eshop",
                table: "eshop_address",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "id_warehouse",
                schema: "eshop",
                table: "eshop_address",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "eshop_admin_filter$admin_filter_search_id_idx",
                schema: "eshop",
                table: "eshop_admin_filter",
                columns: new[] { "employee", "shop", "controller", "action", "filter_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_alias$alias",
                schema: "eshop",
                table: "eshop_alias",
                column: "alias",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_api_client$api_client_client_id_idx",
                schema: "eshop",
                table: "eshop_api_client",
                columns: new[] { "client_id", "external_issuer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_api_client$api_client_client_name_idx",
                schema: "eshop",
                table: "eshop_api_client",
                columns: new[] { "client_name", "external_issuer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "attribute_group",
                schema: "eshop",
                table: "eshop_attribute",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_4653726C67A664FB",
                schema: "eshop",
                table: "eshop_attribute_group_lang",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_4653726CBA299860",
                schema: "eshop",
                table: "eshop_attribute_group_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_DB30BAAC274A50A0",
                schema: "eshop",
                table: "eshop_attribute_group_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_DB30BAAC67A664FB",
                schema: "eshop",
                table: "eshop_attribute_group_shop",
                column: "id_attribute_group");

            migrationBuilder.CreateIndex(
                name: "IDX_3ABE46A77A4F53DC",
                schema: "eshop",
                table: "eshop_attribute_lang",
                column: "id_attribute");

            migrationBuilder.CreateIndex(
                name: "IDX_3ABE46A7BA299860",
                schema: "eshop",
                table: "eshop_attribute_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_A7DD8E67274A50A0",
                schema: "eshop",
                table: "eshop_attribute_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_A7DD8E677A4F53DC",
                schema: "eshop",
                table: "eshop_attribute_shop",
                column: "id_attribute");

            migrationBuilder.CreateIndex(
                name: "eshop_authorization_role$slug",
                schema: "eshop",
                table: "eshop_authorization_role",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "deleted",
                schema: "eshop",
                table: "eshop_carrier",
                columns: new[] { "deleted", "active" });

            migrationBuilder.CreateIndex(
                name: "reference",
                schema: "eshop",
                table: "eshop_carrier",
                columns: new[] { "id_reference", "deleted", "active" });

            migrationBuilder.CreateIndex(
                name: "id_shop",
                schema: "eshop",
                table: "eshop_carrier_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "cart_customer",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_address_delivery",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_address_delivery");

            migrationBuilder.CreateIndex(
                name: "id_address_invoice",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_address_invoice");

            migrationBuilder.CreateIndex(
                name: "id_carrier",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "id_currency",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_currency");

            migrationBuilder.CreateIndex(
                name: "id_guest",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_guest");

            migrationBuilder.CreateIndex(
                name: "id_lang",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_shop_2",
                schema: "eshop",
                table: "eshop_cart",
                columns: new[] { "id_shop", "date_upd" });

            migrationBuilder.CreateIndex(
                name: "id_shop_group",
                schema: "eshop",
                table: "eshop_cart",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop1",
                schema: "eshop",
                table: "eshop_cart",
                columns: new[] { "id_shop", "date_add" });

            migrationBuilder.CreateIndex(
                name: "id_cart_rule",
                schema: "eshop",
                table: "eshop_cart_cart_rule",
                column: "id_cart_rule");

            migrationBuilder.CreateIndex(
                name: "id_cart_order",
                schema: "eshop",
                table: "eshop_cart_product",
                columns: new[] { "id_cart", "date_add", "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_product_attribute",
                schema: "eshop",
                table: "eshop_cart_product",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "date_from",
                schema: "eshop",
                table: "eshop_cart_rule",
                column: "date_from");

            migrationBuilder.CreateIndex(
                name: "date_to",
                schema: "eshop",
                table: "eshop_cart_rule",
                column: "date_to");

            migrationBuilder.CreateIndex(
                name: "group_restriction",
                schema: "eshop",
                table: "eshop_cart_rule",
                columns: new[] { "group_restriction", "active", "date_to" });

            migrationBuilder.CreateIndex(
                name: "group_restriction_2",
                schema: "eshop",
                table: "eshop_cart_rule",
                columns: new[] { "group_restriction", "active", "highlight", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_customer",
                schema: "eshop",
                table: "eshop_cart_rule",
                columns: new[] { "id_customer", "active", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_customer_2",
                schema: "eshop",
                table: "eshop_cart_rule",
                columns: new[] { "id_customer", "active", "highlight", "date_to" });

            migrationBuilder.CreateIndex(
                name: "id_cart_rule_1",
                schema: "eshop",
                table: "eshop_cart_rule_combination",
                column: "id_cart_rule_1");

            migrationBuilder.CreateIndex(
                name: "id_cart_rule_2",
                schema: "eshop",
                table: "eshop_cart_rule_combination",
                column: "id_cart_rule_2");

            migrationBuilder.CreateIndex(
                name: "activenleft",
                schema: "eshop",
                table: "eshop_category",
                columns: new[] { "active", "nleft" });

            migrationBuilder.CreateIndex(
                name: "activenright",
                schema: "eshop",
                table: "eshop_category",
                columns: new[] { "active", "nright" });

            migrationBuilder.CreateIndex(
                name: "category_parent",
                schema: "eshop",
                table: "eshop_category",
                column: "id_parent");

            migrationBuilder.CreateIndex(
                name: "level_depth",
                schema: "eshop",
                table: "eshop_category",
                column: "level_depth");

            migrationBuilder.CreateIndex(
                name: "nleftrightactive",
                schema: "eshop",
                table: "eshop_category",
                columns: new[] { "nleft", "nright", "active" });

            migrationBuilder.CreateIndex(
                name: "nright",
                schema: "eshop",
                table: "eshop_category",
                column: "nright");

            migrationBuilder.CreateIndex(
                name: "id_category",
                schema: "eshop",
                table: "eshop_category_group",
                column: "id_category");

            migrationBuilder.CreateIndex(
                name: "id_group",
                schema: "eshop",
                table: "eshop_category_group",
                column: "id_group");

            migrationBuilder.CreateIndex(
                name: "category_name",
                schema: "eshop",
                table: "eshop_category_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_category1",
                schema: "eshop",
                table: "eshop_category_product",
                columns: new[] { "id_category", "position" });

            migrationBuilder.CreateIndex(
                name: "id_product",
                schema: "eshop",
                table: "eshop_category_product",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "category_parent1",
                schema: "eshop",
                table: "eshop_cms_category",
                column: "id_parent");

            migrationBuilder.CreateIndex(
                name: "category_name1",
                schema: "eshop",
                table: "eshop_cms_category_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_shop2",
                schema: "eshop",
                table: "eshop_cms_category_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_cms_role$name",
                schema: "eshop",
                table: "eshop_cms_role",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop3",
                schema: "eshop",
                table: "eshop_cms_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_shop_group1",
                schema: "eshop",
                table: "eshop_configuration",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop4",
                schema: "eshop",
                table: "eshop_configuration",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "name",
                schema: "eshop",
                table: "eshop_configuration",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_shop_group2",
                schema: "eshop",
                table: "eshop_configuration_kpi",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop5",
                schema: "eshop",
                table: "eshop_configuration_kpi",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "name1",
                schema: "eshop",
                table: "eshop_configuration_kpi",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "date_add",
                schema: "eshop",
                table: "eshop_connections",
                column: "date_add");

            migrationBuilder.CreateIndex(
                name: "id_guest1",
                schema: "eshop",
                table: "eshop_connections",
                column: "id_guest");

            migrationBuilder.CreateIndex(
                name: "id_page",
                schema: "eshop",
                table: "eshop_connections",
                column: "id_page");

            migrationBuilder.CreateIndex(
                name: "connections",
                schema: "eshop",
                table: "eshop_connections_source",
                column: "id_connections");

            migrationBuilder.CreateIndex(
                name: "http_referer",
                schema: "eshop",
                table: "eshop_connections_source",
                column: "http_referer");

            migrationBuilder.CreateIndex(
                name: "orderby",
                schema: "eshop",
                table: "eshop_connections_source",
                column: "date_add");

            migrationBuilder.CreateIndex(
                name: "request_uri",
                schema: "eshop",
                table: "eshop_connections_source",
                column: "request_uri");

            migrationBuilder.CreateIndex(
                name: "id_shop6",
                schema: "eshop",
                table: "eshop_contact_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "country_",
                schema: "eshop",
                table: "eshop_country",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "country_iso_code",
                schema: "eshop",
                table: "eshop_country",
                column: "iso_code");

            migrationBuilder.CreateIndex(
                name: "id_shop7",
                schema: "eshop",
                table: "eshop_country_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "currency_iso_code",
                schema: "eshop",
                table: "eshop_currency",
                column: "iso_code");

            migrationBuilder.CreateIndex(
                name: "id_shop8",
                schema: "eshop",
                table: "eshop_currency_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "customer_login",
                schema: "eshop",
                table: "eshop_customer_group",
                column: "id_group");

            migrationBuilder.CreateIndex(
                name: "id_customer1",
                schema: "eshop",
                table: "eshop_customer_group",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_customer_thread",
                schema: "eshop",
                table: "eshop_customer_message",
                column: "id_customer_thread");

            migrationBuilder.CreateIndex(
                name: "id_employee",
                schema: "eshop",
                table: "eshop_customer_message",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_product1",
                schema: "eshop",
                table: "eshop_customer_message",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "md5_header_index",
                schema: "eshop",
                table: "eshop_customer_message_sync_imap",
                column: "md5_header");

            migrationBuilder.CreateIndex(
                name: "id_contact",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_contact");

            migrationBuilder.CreateIndex(
                name: "id_customer2",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_lang1",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_order",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_product2",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop9",
                schema: "eshop",
                table: "eshop_customer_thread",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_cart_product",
                schema: "eshop",
                table: "eshop_customization",
                columns: new[] { "id_cart", "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_product_attribute1",
                schema: "eshop",
                table: "eshop_customization",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product3",
                schema: "eshop",
                table: "eshop_customization_field",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_carrier1",
                schema: "eshop",
                table: "eshop_delivery",
                columns: new[] { "id_carrier", "id_zone" });

            migrationBuilder.CreateIndex(
                name: "id_range_price",
                schema: "eshop",
                table: "eshop_delivery",
                column: "id_range_price");

            migrationBuilder.CreateIndex(
                name: "id_range_weight",
                schema: "eshop",
                table: "eshop_delivery",
                column: "id_range_weight");

            migrationBuilder.CreateIndex(
                name: "id_zone",
                schema: "eshop",
                table: "eshop_delivery",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "employee_login",
                schema: "eshop",
                table: "eshop_employee",
                columns: new[] { "email", "passwd" });

            migrationBuilder.CreateIndex(
                name: "id_employee_passwd",
                schema: "eshop",
                table: "eshop_employee",
                columns: new[] { "id_employee", "passwd" });

            migrationBuilder.CreateIndex(
                name: "id_profile",
                schema: "eshop",
                table: "eshop_employee",
                column: "id_profile");

            migrationBuilder.CreateIndex(
                name: "IDX_1D8DF9EBBA299860",
                schema: "eshop",
                table: "eshop_employee",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_B10E26A1D449934",
                schema: "eshop",
                table: "eshop_employee_session",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_shop10",
                schema: "eshop",
                table: "eshop_employee_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_feature_flag$UNIQ_91700F175E237E06",
                schema: "eshop",
                table: "eshop_feature_flag",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_lang2",
                schema: "eshop",
                table: "eshop_feature_lang",
                columns: new[] { "id_lang", "name" });

            migrationBuilder.CreateIndex(
                name: "id_feature_value",
                schema: "eshop",
                table: "eshop_feature_product",
                column: "id_feature_value");

            migrationBuilder.CreateIndex(
                name: "id_product4",
                schema: "eshop",
                table: "eshop_feature_product",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop11",
                schema: "eshop",
                table: "eshop_feature_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "feature",
                schema: "eshop",
                table: "eshop_feature_value",
                column: "id_feature");

            migrationBuilder.CreateIndex(
                name: "id_gender",
                schema: "eshop",
                table: "eshop_gender_lang",
                column: "id_gender");

            migrationBuilder.CreateIndex(
                name: "eshop_group_reduction$id_group",
                schema: "eshop",
                table: "eshop_group_reduction",
                columns: new[] { "id_group", "id_category" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop12",
                schema: "eshop",
                table: "eshop_group_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_customer3",
                schema: "eshop",
                table: "eshop_guest",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_operating_system",
                schema: "eshop",
                table: "eshop_guest",
                column: "id_operating_system");

            migrationBuilder.CreateIndex(
                name: "id_web_browser",
                schema: "eshop",
                table: "eshop_guest",
                column: "id_web_browser");

            migrationBuilder.CreateIndex(
                name: "eshop_hook$hook_name",
                schema: "eshop",
                table: "eshop_hook",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_hook_alias$alias",
                schema: "eshop",
                table: "eshop_hook_alias",
                column: "alias",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_hook",
                schema: "eshop",
                table: "eshop_hook_module",
                column: "id_hook");

            migrationBuilder.CreateIndex(
                name: "id_module",
                schema: "eshop",
                table: "eshop_hook_module",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "position",
                schema: "eshop",
                table: "eshop_hook_module",
                columns: new[] { "id_shop", "position" });

            migrationBuilder.CreateIndex(
                name: "id_hook1",
                schema: "eshop",
                table: "eshop_hook_module_exceptions",
                column: "id_hook");

            migrationBuilder.CreateIndex(
                name: "id_module1",
                schema: "eshop",
                table: "eshop_hook_module_exceptions",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "eshop_image$id_product_cover",
                schema: "eshop",
                table: "eshop_image",
                columns: new[] { "id_product", "cover" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_image$idx_product_image",
                schema: "eshop",
                table: "eshop_image",
                columns: new[] { "id_image", "id_product", "cover" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "image_product",
                schema: "eshop",
                table: "eshop_image",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_image",
                schema: "eshop",
                table: "eshop_image_lang",
                column: "id_image");

            migrationBuilder.CreateIndex(
                name: "eshop_image_shop$id_product",
                schema: "eshop",
                table: "eshop_image_shop",
                columns: new[] { "id_product", "id_shop", "cover" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop13",
                schema: "eshop",
                table: "eshop_image_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_image_type$UNIQ_907C95215E237E0614E48A3B",
                schema: "eshop",
                table: "eshop_image_type",
                columns: new[] { "name", "theme_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_2F43BFC7274A50A0",
                schema: "eshop",
                table: "eshop_lang_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_2F43BFC7BA299860",
                schema: "eshop",
                table: "eshop_lang_shop",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "recipient",
                schema: "eshop",
                table: "eshop_mail",
                column: "recipient");

            migrationBuilder.CreateIndex(
                name: "id_shop14",
                schema: "eshop",
                table: "eshop_manufacturer_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_cart",
                schema: "eshop",
                table: "eshop_message",
                column: "id_cart");

            migrationBuilder.CreateIndex(
                name: "id_customer4",
                schema: "eshop",
                table: "eshop_message",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_employee1",
                schema: "eshop",
                table: "eshop_message",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "message_order",
                schema: "eshop",
                table: "eshop_message",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "eshop_meta$page",
                schema: "eshop",
                table: "eshop_meta",
                column: "page",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_lang3",
                schema: "eshop",
                table: "eshop_meta_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "id_shop15",
                schema: "eshop",
                table: "eshop_meta_lang",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_module$name_UNIQUE",
                schema: "eshop",
                table: "eshop_module",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "name2",
                schema: "eshop",
                table: "eshop_module",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_module2",
                schema: "eshop",
                table: "eshop_module_currency",
                column: "id_module");

            migrationBuilder.CreateIndex(
                name: "eshop_module_preference$employee_module",
                schema: "eshop",
                table: "eshop_module_preference",
                columns: new[] { "id_employee", "module" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop16",
                schema: "eshop",
                table: "eshop_module_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_carrier2",
                schema: "eshop",
                table: "eshop_order_carrier",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "id_order_invoice",
                schema: "eshop",
                table: "eshop_order_carrier",
                column: "id_order_invoice");

            migrationBuilder.CreateIndex(
                name: "id_order1",
                schema: "eshop",
                table: "eshop_order_carrier",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_cart_rule1",
                schema: "eshop",
                table: "eshop_order_cart_rule",
                column: "id_cart_rule");

            migrationBuilder.CreateIndex(
                name: "id_order2",
                schema: "eshop",
                table: "eshop_order_cart_rule",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_order_id_order_detail",
                schema: "eshop",
                table: "eshop_order_detail",
                columns: new[] { "id_order", "id_order_detail" });

            migrationBuilder.CreateIndex(
                name: "id_tax_rules_group",
                schema: "eshop",
                table: "eshop_order_detail",
                column: "id_tax_rules_group");

            migrationBuilder.CreateIndex(
                name: "order_detail_order",
                schema: "eshop",
                table: "eshop_order_detail",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "product_attribute_id",
                schema: "eshop",
                table: "eshop_order_detail",
                column: "product_attribute_id");

            migrationBuilder.CreateIndex(
                name: "product_id",
                schema: "eshop",
                table: "eshop_order_detail",
                columns: new[] { "product_id", "product_attribute_id" });

            migrationBuilder.CreateIndex(
                name: "id_order_detail",
                schema: "eshop",
                table: "eshop_order_detail_tax",
                column: "id_order_detail");

            migrationBuilder.CreateIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_order_detail_tax",
                column: "id_tax");

            migrationBuilder.CreateIndex(
                name: "id_employee2",
                schema: "eshop",
                table: "eshop_order_history",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_order_state",
                schema: "eshop",
                table: "eshop_order_history",
                column: "id_order_state");

            migrationBuilder.CreateIndex(
                name: "order_history_order",
                schema: "eshop",
                table: "eshop_order_history",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_order3",
                schema: "eshop",
                table: "eshop_order_invoice",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "id_order4",
                schema: "eshop",
                table: "eshop_order_invoice_payment",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "order_payment",
                schema: "eshop",
                table: "eshop_order_invoice_payment",
                column: "id_order_payment");

            migrationBuilder.CreateIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_order_invoice_tax",
                column: "id_tax");

            migrationBuilder.CreateIndex(
                name: "order_reference",
                schema: "eshop",
                table: "eshop_order_payment",
                column: "order_reference");

            migrationBuilder.CreateIndex(
                name: "id_order5",
                schema: "eshop",
                table: "eshop_order_return",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "order_return_customer",
                schema: "eshop",
                table: "eshop_order_return",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_order6",
                schema: "eshop",
                table: "eshop_order_slip",
                column: "id_order");

            migrationBuilder.CreateIndex(
                name: "order_slip_customer",
                schema: "eshop",
                table: "eshop_order_slip",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "module_name",
                schema: "eshop",
                table: "eshop_order_state",
                column: "module_name");

            migrationBuilder.CreateIndex(
                name: "product_item",
                schema: "eshop",
                table: "eshop_pack",
                columns: new[] { "id_product_item", "id_product_attribute_item" });

            migrationBuilder.CreateIndex(
                name: "id_object",
                schema: "eshop",
                table: "eshop_page",
                column: "id_object");

            migrationBuilder.CreateIndex(
                name: "id_page_type",
                schema: "eshop",
                table: "eshop_page",
                column: "id_page_type");

            migrationBuilder.CreateIndex(
                name: "name3",
                schema: "eshop",
                table: "eshop_page_type",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "date_add1",
                schema: "eshop",
                table: "eshop_product",
                column: "date_add");

            migrationBuilder.CreateIndex(
                name: "id_category_default",
                schema: "eshop",
                table: "eshop_product",
                column: "id_category_default");

            migrationBuilder.CreateIndex(
                name: "indexed",
                schema: "eshop",
                table: "eshop_product",
                column: "indexed");

            migrationBuilder.CreateIndex(
                name: "product_manufacturer",
                schema: "eshop",
                table: "eshop_product",
                columns: new[] { "id_manufacturer", "id_product" });

            migrationBuilder.CreateIndex(
                name: "product_supplier",
                schema: "eshop",
                table: "eshop_product",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "reference_idx",
                schema: "eshop",
                table: "eshop_product",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "state",
                schema: "eshop",
                table: "eshop_product",
                columns: new[] { "state", "date_upd" });

            migrationBuilder.CreateIndex(
                name: "supplier_reference_idx",
                schema: "eshop",
                table: "eshop_product",
                column: "supplier_reference");

            migrationBuilder.CreateIndex(
                name: "eshop_product_attribute$product_default",
                schema: "eshop",
                table: "eshop_product_attribute",
                columns: new[] { "id_product", "default_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_product_id_product_attribute",
                schema: "eshop",
                table: "eshop_product_attribute",
                columns: new[] { "id_product_attribute", "id_product" });

            migrationBuilder.CreateIndex(
                name: "product_attribute_product",
                schema: "eshop",
                table: "eshop_product_attribute",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "reference1",
                schema: "eshop",
                table: "eshop_product_attribute",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "supplier_reference",
                schema: "eshop",
                table: "eshop_product_attribute",
                column: "supplier_reference");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute2",
                schema: "eshop",
                table: "eshop_product_attribute_combination",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_image1",
                schema: "eshop",
                table: "eshop_product_attribute_image",
                column: "id_image");

            migrationBuilder.CreateIndex(
                name: "eshop_product_attribute_shop$id_product",
                schema: "eshop",
                table: "eshop_product_attribute_shop",
                columns: new[] { "id_product", "id_shop", "default_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_product_download$id_product",
                schema: "eshop",
                table: "eshop_product_download",
                column: "id_product",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "product_active",
                schema: "eshop",
                table: "eshop_product_download",
                columns: new[] { "id_product", "active" });

            migrationBuilder.CreateIndex(
                name: "id_lang4",
                schema: "eshop",
                table: "eshop_product_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "name4",
                schema: "eshop",
                table: "eshop_product_lang",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "quantity",
                schema: "eshop",
                table: "eshop_product_sale",
                column: "quantity");

            migrationBuilder.CreateIndex(
                name: "date_add2",
                schema: "eshop",
                table: "eshop_product_shop",
                columns: new[] { "date_add", "active", "visibility" });

            migrationBuilder.CreateIndex(
                name: "id_category_default1",
                schema: "eshop",
                table: "eshop_product_shop",
                column: "id_category_default");

            migrationBuilder.CreateIndex(
                name: "indexed1",
                schema: "eshop",
                table: "eshop_product_shop",
                columns: new[] { "indexed", "active", "id_product" });

            migrationBuilder.CreateIndex(
                name: "shop_tax",
                schema: "eshop",
                table: "eshop_product_shop",
                columns: new[] { "id_shop", "id_tax_rules_group" });

            migrationBuilder.CreateIndex(
                name: "eshop_product_supplier$id_product",
                schema: "eshop",
                table: "eshop_product_supplier",
                columns: new[] { "id_product", "id_product_attribute", "id_supplier" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_supplier1",
                schema: "eshop",
                table: "eshop_product_supplier",
                columns: new[] { "id_supplier", "id_product" });

            migrationBuilder.CreateIndex(
                name: "id_lang5",
                schema: "eshop",
                table: "eshop_product_tag",
                columns: new[] { "id_lang", "id_tag" });

            migrationBuilder.CreateIndex(
                name: "id_tag",
                schema: "eshop",
                table: "eshop_product_tag",
                column: "id_tag");

            migrationBuilder.CreateIndex(
                name: "eshop_range_price$id_carrier",
                schema: "eshop",
                table: "eshop_range_price",
                columns: new[] { "id_carrier", "delimiter1", "delimiter2" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_range_weight$id_carrier",
                schema: "eshop",
                table: "eshop_range_weight",
                columns: new[] { "id_carrier", "delimiter1", "delimiter2" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "object_name",
                schema: "eshop",
                table: "eshop_required_field",
                column: "object_name");

            migrationBuilder.CreateIndex(
                name: "id_risk",
                schema: "eshop",
                table: "eshop_risk_lang",
                column: "id_risk");

            migrationBuilder.CreateIndex(
                name: "id_product5",
                schema: "eshop",
                table: "eshop_search_index",
                columns: new[] { "id_product", "weight" });

            migrationBuilder.CreateIndex(
                name: "eshop_search_word$id_lang",
                schema: "eshop",
                table: "eshop_search_word",
                columns: new[] { "id_lang", "id_shop", "word" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_CBDFBB9EF5C9E40",
                schema: "eshop",
                table: "eshop_shop",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "eshop_shop_url$full_shop_url",
                schema: "eshop",
                table: "eshop_shop_url",
                columns: new[] { "domain", "physical_uri", "virtual_uri" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "eshop_shop_url$full_shop_url_ssl",
                schema: "eshop",
                table: "eshop_shop_url",
                columns: new[] { "domain_ssl", "physical_uri", "virtual_uri" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop17",
                schema: "eshop",
                table: "eshop_shop_url",
                columns: new[] { "id_shop", "main" });

            migrationBuilder.CreateIndex(
                name: "IDX_279F19DA274A50A0",
                schema: "eshop",
                table: "eshop_shop_url",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "cache_id",
                schema: "eshop",
                table: "eshop_smarty_cache",
                column: "cache_id");

            migrationBuilder.CreateIndex(
                name: "modified",
                schema: "eshop",
                table: "eshop_smarty_cache",
                column: "modified");

            migrationBuilder.CreateIndex(
                name: "name5",
                schema: "eshop",
                table: "eshop_smarty_cache",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "eshop_specific_price$id_product_2",
                schema: "eshop",
                table: "eshop_specific_price",
                columns: new[] { "id_product", "id_product_attribute", "id_customer", "id_cart", "from", "to", "id_shop", "id_shop_group", "id_currency", "id_country", "id_group", "from_quantity", "id_specific_price_rule" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "from",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "from");

            migrationBuilder.CreateIndex(
                name: "from_quantity",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "from_quantity");

            migrationBuilder.CreateIndex(
                name: "id_cart1",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "id_cart");

            migrationBuilder.CreateIndex(
                name: "id_customer5",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute3",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product6",
                schema: "eshop",
                table: "eshop_specific_price",
                columns: new[] { "id_product", "id_shop", "id_currency", "id_country", "id_group", "id_customer", "from_quantity", "from", "to" });

            migrationBuilder.CreateIndex(
                name: "id_shop18",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_specific_price_rule",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "id_specific_price_rule");

            migrationBuilder.CreateIndex(
                name: "to",
                schema: "eshop",
                table: "eshop_specific_price",
                column: "to");

            migrationBuilder.CreateIndex(
                name: "eshop_specific_price_priority$id_product",
                schema: "eshop",
                table: "eshop_specific_price_priority",
                column: "id_product",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_product7",
                schema: "eshop",
                table: "eshop_specific_price_rule",
                columns: new[] { "id_shop", "id_currency", "id_country", "id_group", "from_quantity", "from", "to" });

            migrationBuilder.CreateIndex(
                name: "id_specific_price_rule_condition_group",
                schema: "eshop",
                table: "eshop_specific_price_rule_condition",
                column: "id_specific_price_rule_condition_group");

            migrationBuilder.CreateIndex(
                name: "id_country1",
                schema: "eshop",
                table: "eshop_state",
                column: "id_country");

            migrationBuilder.CreateIndex(
                name: "id_zone1",
                schema: "eshop",
                table: "eshop_state",
                column: "id_zone");

            migrationBuilder.CreateIndex(
                name: "name6",
                schema: "eshop",
                table: "eshop_state",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute4",
                schema: "eshop",
                table: "eshop_stock",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product8",
                schema: "eshop",
                table: "eshop_stock",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_warehouse1",
                schema: "eshop",
                table: "eshop_stock",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "eshop_stock_available$product_sqlstock",
                schema: "eshop",
                table: "eshop_stock_available",
                columns: new[] { "id_product", "id_product_attribute", "id_shop", "id_shop_group" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_product_attribute5",
                schema: "eshop",
                table: "eshop_stock_available",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product9",
                schema: "eshop",
                table: "eshop_stock_available",
                column: "id_product");

            migrationBuilder.CreateIndex(
                name: "id_shop_group3",
                schema: "eshop",
                table: "eshop_stock_available",
                column: "id_shop_group");

            migrationBuilder.CreateIndex(
                name: "id_shop19",
                schema: "eshop",
                table: "eshop_stock_available",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_stock",
                schema: "eshop",
                table: "eshop_stock_mvt",
                column: "id_stock");

            migrationBuilder.CreateIndex(
                name: "id_stock_mvt_reason",
                schema: "eshop",
                table: "eshop_stock_mvt",
                column: "id_stock_mvt_reason");

            migrationBuilder.CreateIndex(
                name: "id_shop20",
                schema: "eshop",
                table: "eshop_store_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_shop21",
                schema: "eshop",
                table: "eshop_supplier_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_supplier2",
                schema: "eshop",
                table: "eshop_supply_order",
                column: "id_supplier");

            migrationBuilder.CreateIndex(
                name: "id_warehouse2",
                schema: "eshop",
                table: "eshop_supply_order",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "reference2",
                schema: "eshop",
                table: "eshop_supply_order",
                column: "reference");

            migrationBuilder.CreateIndex(
                name: "id_product_attribute6",
                schema: "eshop",
                table: "eshop_supply_order_detail",
                column: "id_product_attribute");

            migrationBuilder.CreateIndex(
                name: "id_product_product_attribute",
                schema: "eshop",
                table: "eshop_supply_order_detail",
                columns: new[] { "id_product", "id_product_attribute" });

            migrationBuilder.CreateIndex(
                name: "id_supply_order",
                schema: "eshop",
                table: "eshop_supply_order_detail",
                columns: new[] { "id_supply_order", "id_product" });

            migrationBuilder.CreateIndex(
                name: "id_employee3",
                schema: "eshop",
                table: "eshop_supply_order_history",
                column: "id_employee");

            migrationBuilder.CreateIndex(
                name: "id_state1",
                schema: "eshop",
                table: "eshop_supply_order_history",
                column: "id_state");

            migrationBuilder.CreateIndex(
                name: "id_supply_order1",
                schema: "eshop",
                table: "eshop_supply_order_history",
                column: "id_supply_order");

            migrationBuilder.CreateIndex(
                name: "id_supply_order_detail",
                schema: "eshop",
                table: "eshop_supply_order_receipt_history",
                column: "id_supply_order_detail");

            migrationBuilder.CreateIndex(
                name: "id_supply_order_state",
                schema: "eshop",
                table: "eshop_supply_order_receipt_history",
                column: "id_supply_order_state");

            migrationBuilder.CreateIndex(
                name: "IDX_CFD9262DBA299860",
                schema: "eshop",
                table: "eshop_tab_lang",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "IDX_CFD9262DED47AB56",
                schema: "eshop",
                table: "eshop_tab_lang",
                column: "id_tab");

            migrationBuilder.CreateIndex(
                name: "eshop_tab_module_preference$employee_module",
                schema: "eshop",
                table: "eshop_tab_module_preference",
                columns: new[] { "id_employee", "id_tab", "module" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_lang6",
                schema: "eshop",
                table: "eshop_tag",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "tag_name",
                schema: "eshop",
                table: "eshop_tag",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "id_group1",
                schema: "eshop",
                table: "eshop_tag_count",
                columns: new[] { "id_group", "id_lang", "id_shop", "counter" });

            migrationBuilder.CreateIndex(
                name: "category_getproducts",
                schema: "eshop",
                table: "eshop_tax_rule",
                columns: new[] { "id_tax_rules_group", "id_country", "id_state", "zipcode_from" });

            migrationBuilder.CreateIndex(
                name: "id_tax",
                schema: "eshop",
                table: "eshop_tax_rule",
                column: "id_tax");

            migrationBuilder.CreateIndex(
                name: "id_tax_rules_group1",
                schema: "eshop",
                table: "eshop_tax_rule",
                column: "id_tax_rules_group");

            migrationBuilder.CreateIndex(
                name: "id_shop22",
                schema: "eshop",
                table: "eshop_tax_rules_group_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "IDX_ADEBEB36BA299860",
                schema: "eshop",
                table: "eshop_translation",
                column: "id_lang");

            migrationBuilder.CreateIndex(
                name: "key",
                schema: "eshop",
                table: "eshop_translation",
                column: "domain");

            migrationBuilder.CreateIndex(
                name: "id_carrier3",
                schema: "eshop",
                table: "eshop_warehouse_carrier",
                column: "id_carrier");

            migrationBuilder.CreateIndex(
                name: "id_warehouse3",
                schema: "eshop",
                table: "eshop_warehouse_carrier",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "eshop_warehouse_product_location$id_product",
                schema: "eshop",
                table: "eshop_warehouse_product_location",
                columns: new[] { "id_product", "id_product_attribute", "id_warehouse" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_shop23",
                schema: "eshop",
                table: "eshop_warehouse_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "id_warehouse4",
                schema: "eshop",
                table: "eshop_warehouse_shop",
                column: "id_warehouse");

            migrationBuilder.CreateIndex(
                name: "key1",
                schema: "eshop",
                table: "eshop_webservice_account",
                column: "key");

            migrationBuilder.CreateIndex(
                name: "id_shop24",
                schema: "eshop",
                table: "eshop_webservice_account_shop",
                column: "id_shop");

            migrationBuilder.CreateIndex(
                name: "eshop_webservice_permission$resource_2",
                schema: "eshop",
                table: "eshop_webservice_permission",
                columns: new[] { "resource", "method", "id_webservice_account" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_webservice_account",
                schema: "eshop",
                table: "eshop_webservice_permission",
                column: "id_webservice_account");

            migrationBuilder.CreateIndex(
                name: "method",
                schema: "eshop",
                table: "eshop_webservice_permission",
                column: "method");

            migrationBuilder.CreateIndex(
                name: "resource",
                schema: "eshop",
                table: "eshop_webservice_permission",
                column: "resource");

            migrationBuilder.CreateIndex(
                name: "id_shop25",
                schema: "eshop",
                table: "eshop_zone_shop",
                column: "id_shop");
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
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_accessory",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_address",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_address_format",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_admin_filter",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_alias",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_api_client",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attachment",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attachment_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute_group_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_attribute_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_authorization_role",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier_tax_rules_group_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_carrier_zone",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_cart_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_product",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_combination",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_country",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_product_rule_value",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cart_rule_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_category",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_category_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_category_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_category_product",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_category_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_category",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_category_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_category_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_role",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_role_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_cms_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_configuration",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_configuration_kpi",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_configuration_kpi_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_configuration_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_connections",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_connections_page",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_connections_source",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_contact",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_contact_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_contact_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_country",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_country_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_country_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_currency",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_currency_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_currency_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer_message",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer_message_sync_imap",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer_session",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customer_thread",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customization",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customization_field",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customization_field_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_customized_data",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_date_range",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_delivery",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_employee",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_employee_session",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_employee_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_flag",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_product",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_value",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_feature_value_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_gender",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_gender_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_group_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_group_reduction",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_group_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_guest",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_hook",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_hook_alias",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_hook_module",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_hook_module_exceptions",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_image",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_image_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_image_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_image_type",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_import_match",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_lang_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_log",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_mail",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_manufacturer_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_memcached_servers",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_message",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_message_readed",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_meta",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_meta_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_access",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_country",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_currency",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_history",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_preference",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_module_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_mutation",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_operating_system",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_cart_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_detail",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_detail_tax",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_history",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice_payment",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_invoice_tax",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_message",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_message_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_payment",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_return",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_return_detail",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_return_state",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_return_state_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_slip",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_slip_detail",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_state",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_order_state_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_orders",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_pack",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_page",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_page_type",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_page_viewed",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attachment",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_combination",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_image",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_attribute_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_country_tax",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_download",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_group_reduction_cache",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_sale",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_supplier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_product_tag",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_profile",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_profile_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_quick_access",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_quick_access_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_range_price",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_range_weight",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_request_sql",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_required_field",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_risk",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_risk_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_search_engine",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_search_index",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_search_word",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_shop_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_shop_url",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_smarty_cache",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_smarty_last_flush",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_smarty_lazy_cache",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_specific_price",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_priority",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule_condition",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_specific_price_rule_condition_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_state",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_stock",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_stock_available",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt_reason",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_stock_mvt_reason_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_store",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_store_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_store_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supplier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supplier_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supplier_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_detail",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_history",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_receipt_history",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_state",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_supply_order_state_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tab",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tab_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tab_module_preference",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tag",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tag_count",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tax",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tax_lang",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tax_rule",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tax_rules_group",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_tax_rules_group_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_timezone",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_translation",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_warehouse",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_carrier",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_product_location",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_warehouse_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_web_browser",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_webservice_account",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_webservice_account_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_webservice_permission",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_zone",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop_zone_shop",
                schema: "eshop");

            migrationBuilder.DropTable(
                name: "eshop.eshop_image_data");

            migrationBuilder.DropTable(
                name: "eshop.eshop_session_user");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
