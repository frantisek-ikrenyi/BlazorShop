#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductServiceLink
{
    public long IdProductServiceLink { get; set; }
    public long IdProduct { get; set; }
    public long IdProductAttribute { get; set; }
    public long IdProductService { get; set; }
    public string? ExclusiveGroup { get; set; }
    public bool Required { get; set; }
    public bool Recommended { get; set; }
    public int Position { get; set; }
    public bool Active { get; set; } = true;
    public virtual EshopProduct Product { get; set; } = null!;
    public virtual EshopProductService ProductService { get; set; } = null!;
    public virtual ICollection<EshopCartProductService> CartProductServices { get; set; } = new List<EshopCartProductService>();
}
