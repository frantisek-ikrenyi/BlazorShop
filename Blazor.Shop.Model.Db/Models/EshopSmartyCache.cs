using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSmartyCache
{
    public string IdSmartyCache { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? CacheId { get; set; }

    public DateTime Modified { get; set; }

    public string Content { get; set; } = null!;
}
