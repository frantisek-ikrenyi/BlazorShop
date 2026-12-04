using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConnection
{
    public long IdConnections { get; set; }

    public long IdShopGroup { get; set; }

    public long IdShop { get; set; }

    public long IdGuest { get; set; }

    public long IdPage { get; set; }

    public long? IpAddress { get; set; }

    public DateTime DateAdd { get; set; }

    public string? HttpReferer { get; set; }
}
