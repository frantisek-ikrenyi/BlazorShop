using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStockAvailable
{
    public long IdStockAvailable { get; set; }

    public long IdProduct { get; set; }

    public long IdProductAttribute { get; set; }

    public long IdShop { get; set; }

    public long IdShopGroup { get; set; }

    public int Quantity { get; set; }

    public int PhysicalQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public byte DependsOnStock { get; set; }

    public byte OutOfStock { get; set; }

    public string Location { get; set; } = null!;
}
