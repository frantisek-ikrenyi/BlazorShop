using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSpecificPriceRule
{
    public long IdSpecificPriceRule { get; set; }

    public string Name { get; set; } = null!;

    public long IdShop { get; set; }

    public long IdCurrency { get; set; }

    public long IdCountry { get; set; }

    public long IdGroup { get; set; }

    public int FromQuantity { get; set; }

    public decimal? Price { get; set; }

    public decimal Reduction { get; set; }

    public short ReductionTax { get; set; }

    public string ReductionType { get; set; } = null!;

    public DateTime From { get; set; }

    public DateTime To { get; set; }
}
