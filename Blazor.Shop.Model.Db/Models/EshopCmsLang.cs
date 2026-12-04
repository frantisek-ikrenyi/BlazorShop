using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCmsLang
{
    public long IdCms { get; set; }

    public long IdLang { get; set; }

    public long IdShop { get; set; }

    public string MetaTitle { get; set; } = null!;

    public string? HeadSeoTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? Content { get; set; }

    public string LinkRewrite { get; set; } = null!;
}
