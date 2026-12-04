using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopImageShop
{
    public long IdProduct { get; set; }

    public long IdImage { get; set; }

    public long IdShop { get; set; }

    public byte? Cover { get; set; }
}
