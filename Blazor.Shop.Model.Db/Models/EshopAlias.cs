using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAlias
{
    public long IdAlias { get; set; }

    public string Alias { get; set; } = null!;

    public string Search { get; set; } = null!;

    public short Active { get; set; }
}
