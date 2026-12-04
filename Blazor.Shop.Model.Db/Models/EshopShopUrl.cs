using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopShopUrl
{
    public long IdShopUrl { get; set; }

    public long IdShop { get; set; }

    public string Domain { get; set; } = null!;

    public string DomainSsl { get; set; } = null!;

    public string PhysicalUri { get; set; } = null!;

    public string VirtualUri { get; set; } = null!;

    public short Main { get; set; }

    public short Active { get; set; }
}
