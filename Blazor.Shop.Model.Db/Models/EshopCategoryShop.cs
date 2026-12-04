using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCategoryShop
{
    public int IdCategory { get; set; }

    public int IdShop { get; set; }

    public long Position { get; set; }
}
