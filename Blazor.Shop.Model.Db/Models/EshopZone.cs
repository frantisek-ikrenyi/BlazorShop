using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopZone
{
    public long IdZone { get; set; }

    public string Name { get; set; } = null!;

    public byte Active { get; set; }
}
