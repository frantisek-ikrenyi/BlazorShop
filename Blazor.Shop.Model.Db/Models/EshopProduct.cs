using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProduct
{
    public long IdProduct { get; set; }

    public long? IdSupplier { get; set; }

    public long? IdManufacturer { get; set; }

    public long? IdCategoryDefault { get; set; }

    public long IdShopDefault { get; set; }

    public long IdTaxRulesGroup { get; set; }

    public byte OnSale { get; set; }

    public byte OnlineOnly { get; set; }

    public string? Ean13 { get; set; }

    public string? Isbn { get; set; }

    public string? Upc { get; set; }

    public string? Mpn { get; set; }

    public decimal Ecotax { get; set; }

    public int Quantity { get; set; }

    public long MinimalQuantity { get; set; }

    public int? LowStockThreshold { get; set; }

    public short LowStockAlert { get; set; }

    public decimal Price { get; set; }

    public decimal WholesalePrice { get; set; }

    public string? Unity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal UnitPriceRatio { get; set; }

    public decimal AdditionalShippingCost { get; set; }

    public string? Reference { get; set; }

    public string? SupplierReference { get; set; }

    public string Location { get; set; } = null!;

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public decimal Depth { get; set; }

    public decimal Weight { get; set; }

    public long OutOfStock { get; set; }

    public byte AdditionalDeliveryTimes { get; set; }

    public short? QuantityDiscount { get; set; }

    public short Customizable { get; set; }

    public short UploadableFiles { get; set; }

    public short TextFields { get; set; }

    public byte Active { get; set; }

    public string RedirectType { get; set; } = null!;

    public long IdTypeRedirected { get; set; }

    public short AvailableForOrder { get; set; }

    public DateOnly? AvailableDate { get; set; }

    public short ShowCondition { get; set; }

    public string Condition { get; set; } = null!;

    public short ShowPrice { get; set; }

    public short Indexed { get; set; }

    public string Visibility { get; set; } = null!;

    public short CacheIsPack { get; set; }

    public short CacheHasAttachments { get; set; }

    public short IsVirtual { get; set; }

    public long? CacheDefaultAttribute { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public short AdvancedStockManagement { get; set; }

    public long PackStockType { get; set; }

    public long State { get; set; }

    public string ProductType { get; set; } = null!;
}
