using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopHookModule
{
    public long IdModule { get; set; }

    public long IdShop { get; set; }

    public long IdHook { get; set; }

    public byte Position { get; set; }
}
