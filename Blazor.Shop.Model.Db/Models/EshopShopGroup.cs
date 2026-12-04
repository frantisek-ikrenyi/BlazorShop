using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopShopGroup
{
    public int IdShopGroup { get; set; }

    public string Name { get; set; } = null!;

    public string Color { get; set; } = null!;

    public short ShareCustomer { get; set; }

    public short ShareOrder { get; set; }

    public short ShareStock { get; set; }

    public short Active { get; set; }

    public short Deleted { get; set; }
}
