using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopModule
{
    public long IdModule { get; set; }

    public string Name { get; set; } = null!;

    public byte Active { get; set; }

    public string Version { get; set; } = null!;
}
