using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTabModulePreference
{
    public int IdTabModulePreference { get; set; }

    public int IdEmployee { get; set; }

    public int IdTab { get; set; }

    public string Module { get; set; } = null!;
}
