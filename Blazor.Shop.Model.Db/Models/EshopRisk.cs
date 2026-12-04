using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopRisk
{
    public long IdRisk { get; set; }

    public short Percent { get; set; }

    public string? Color { get; set; }
}
