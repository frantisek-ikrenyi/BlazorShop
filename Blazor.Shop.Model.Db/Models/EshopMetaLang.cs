using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMetaLang
{
    public long IdMeta { get; set; }

    public long IdShop { get; set; }

    public long IdLang { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string UrlRewrite { get; set; } = null!;
}
