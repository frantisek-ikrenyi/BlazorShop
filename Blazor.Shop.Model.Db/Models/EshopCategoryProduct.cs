using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCategoryProduct
{
    public long IdCategory { get; set; }

    public long IdProduct { get; set; }

    public long Position { get; set; }
}
