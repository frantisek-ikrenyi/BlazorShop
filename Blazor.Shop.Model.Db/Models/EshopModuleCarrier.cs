using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopModuleCarrier
{
    public long IdModule { get; set; }

    public long IdShop { get; set; }

    public int IdReference { get; set; }
}
