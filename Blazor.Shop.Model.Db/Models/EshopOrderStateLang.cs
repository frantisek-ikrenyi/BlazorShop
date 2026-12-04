using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderStateLang
{
    public long IdOrderState { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string Template { get; set; } = null!;
}
