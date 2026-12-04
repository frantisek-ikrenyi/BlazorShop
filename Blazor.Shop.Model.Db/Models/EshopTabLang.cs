using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTabLang
{
    public int IdTab { get; set; }

    public int IdLang { get; set; }

    public string Name { get; set; } = null!;
}
