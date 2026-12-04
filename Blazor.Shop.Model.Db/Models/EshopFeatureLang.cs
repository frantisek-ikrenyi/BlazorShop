using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopFeatureLang
{
    public long IdFeature { get; set; }

    public long IdLang { get; set; }

    public string? Name { get; set; }
}
