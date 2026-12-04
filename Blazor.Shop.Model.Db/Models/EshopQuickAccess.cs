using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopQuickAccess
{
    public long IdQuickAccess { get; set; }

    public short NewWindow { get; set; }

    public string Link { get; set; } = null!;
}
