using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopHookAlias
{
    public long IdHookAlias { get; set; }

    public string Alias { get; set; } = null!;

    public string Name { get; set; } = null!;
}
