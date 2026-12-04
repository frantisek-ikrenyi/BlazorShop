using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopModuleShop
{
    public long IdModule { get; set; }

    public long IdShop { get; set; }

    public short EnableDevice { get; set; }
}
