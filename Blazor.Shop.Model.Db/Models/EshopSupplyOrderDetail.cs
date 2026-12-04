using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrderDetail
{
    public long IdSupplyOrderDetail { get; set; }

    public long IdSupplyOrder { get; set; }

    public long IdCurrency { get; set; }

    public long IdProduct { get; set; }

    public long IdProductAttribute { get; set; }

    public string Reference { get; set; } = null!;

    public string SupplierReference { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Ean13 { get; set; }

    public string? Isbn { get; set; }

    public string? Upc { get; set; }

    public string? Mpn { get; set; }

    public decimal? ExchangeRate { get; set; }

    public decimal? UnitPriceTe { get; set; }

    public long QuantityExpected { get; set; }

    public long QuantityReceived { get; set; }

    public decimal? PriceTe { get; set; }

    public decimal? DiscountRate { get; set; }

    public decimal? DiscountValueTe { get; set; }

    public decimal? PriceWithDiscountTe { get; set; }

    public decimal? TaxRate { get; set; }

    public decimal? TaxValue { get; set; }

    public decimal? PriceTi { get; set; }

    public decimal? TaxValueWithOrderDiscount { get; set; }

    public decimal? PriceWithOrderDiscountTe { get; set; }
}
