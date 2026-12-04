using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopPageViewed
{
    public long IdPage { get; set; }

    public long IdShopGroup { get; set; }

    public long IdShop { get; set; }

    public long IdDateRange { get; set; }

    public long Counter { get; set; }
}
