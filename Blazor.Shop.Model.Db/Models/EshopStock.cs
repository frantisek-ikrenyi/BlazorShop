using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStock
{
    public long IdStock { get; set; }

    public long IdWarehouse { get; set; }

    public long IdProduct { get; set; }

    public long IdProductAttribute { get; set; }

    public string Reference { get; set; } = null!;

    public string? Ean13 { get; set; }

    public string? Isbn { get; set; }

    public string? Upc { get; set; }

    public string? Mpn { get; set; }

    public long PhysicalQuantity { get; set; }

    public long UsableQuantity { get; set; }

    public decimal? PriceTe { get; set; }
}
