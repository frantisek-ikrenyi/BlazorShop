using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartRuleLang
{
    public long IdCartRule { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;
}
