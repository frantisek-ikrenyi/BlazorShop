using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopShop
{
    public int IdShop { get; set; }

    public int IdShopGroup { get; set; }

    public string Name { get; set; } = null!;

    public string Color { get; set; } = null!;

    public int IdCategory { get; set; }

    public string ThemeName { get; set; } = null!;

    public short Active { get; set; }

    public short Deleted { get; set; }
}
