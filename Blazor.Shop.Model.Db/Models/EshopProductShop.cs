using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductShop
{
    public long IdProduct { get; set; }

    public long IdShop { get; set; }

    public long? IdCategoryDefault { get; set; }

    public long IdTaxRulesGroup { get; set; }

    public byte OnSale { get; set; }

    public byte OnlineOnly { get; set; }

    public decimal Ecotax { get; set; }

    public long MinimalQuantity { get; set; }

    public int? LowStockThreshold { get; set; }

    public short LowStockAlert { get; set; }

    public decimal Price { get; set; }

    public decimal WholesalePrice { get; set; }

    public string? Unity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal UnitPriceRatio { get; set; }

    public decimal AdditionalShippingCost { get; set; }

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

    public long? CacheDefaultAttribute { get; set; }

    public short AdvancedStockManagement { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public long PackStockType { get; set; }
}
