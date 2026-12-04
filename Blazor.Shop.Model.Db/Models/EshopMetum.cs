using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMetum
{
    public long IdMeta { get; set; }

    public string Page { get; set; } = null!;

    public byte Configurable { get; set; }
}
