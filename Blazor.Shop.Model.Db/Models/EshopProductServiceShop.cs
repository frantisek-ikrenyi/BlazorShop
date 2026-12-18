#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductServiceShop
{
    public long IdProductService { get; set; }
    public long IdShop { get; set; }
    public bool Active { get; set; } = true;
    public decimal? Percentage { get; set; }
    public decimal? Price { get; set; }
    public decimal? MinimumProductPrice { get; set; }
    public decimal? MaximumProductPrice { get; set; }
    public long IdTaxRulesGroup { get; set; }
    public virtual EshopProductService ProductService { get; set; } = null!;
    public virtual EshopShop Shop { get; set; } = null!;
}
