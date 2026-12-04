using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductAttribute
{
    public long IdProductAttribute { get; set; }

    public long IdProduct { get; set; }

    public string? Reference { get; set; }

    public string? SupplierReference { get; set; }

    public string? Ean13 { get; set; }

    public string? Isbn { get; set; }

    public string? Upc { get; set; }

    public string? Mpn { get; set; }

    public decimal WholesalePrice { get; set; }

    public decimal Price { get; set; }

    public decimal Ecotax { get; set; }

    public decimal Weight { get; set; }

    public decimal UnitPriceImpact { get; set; }

    public byte? DefaultOn { get; set; }

    public long MinimalQuantity { get; set; }

    public int? LowStockThreshold { get; set; }

    public short LowStockAlert { get; set; }

    public DateOnly? AvailableDate { get; set; }
}
