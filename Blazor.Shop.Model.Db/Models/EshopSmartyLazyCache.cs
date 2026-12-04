using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSmartyLazyCache
{
    public string TemplateHash { get; set; } = null!;

    public string CacheId { get; set; } = null!;

    public string CompileId { get; set; } = null!;

    public string Filepath { get; set; } = null!;

    public DateTime LastUpdate { get; set; }
}
