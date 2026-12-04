using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCmsCategoryLang
{
    public long IdCmsCategory { get; set; }

    public long IdLang { get; set; }

    public long IdShop { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string LinkRewrite { get; set; } = null!;

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }
}
