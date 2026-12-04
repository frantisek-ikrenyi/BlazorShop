using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSmartyLastFlush
{
    public string Type { get; set; } = null!;

    public DateTime LastFlush { get; set; }
}
