using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductLang
{
    public long IdProduct { get; set; }

    public long IdShop { get; set; }

    public long IdLang { get; set; }

    public string? Description { get; set; }

    public string? DescriptionShort { get; set; }

    public string LinkRewrite { get; set; } = null!;

    public string? MetaDescription { get; set; }

    public string? MetaTitle { get; set; }

    public string Name { get; set; } = null!;

    public string? AvailableNow { get; set; }

    public string? AvailableLater { get; set; }

    public string? DeliveryInStock { get; set; }

    public string? DeliveryOutStock { get; set; }
}
