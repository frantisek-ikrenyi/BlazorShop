using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTab
{
    public int IdTab { get; set; }

    public int IdParent { get; set; }

    public int Position { get; set; }

    public string? Module { get; set; }

    public string ClassName { get; set; } = null!;

    public string? RouteName { get; set; }

    public short Active { get; set; }

    public short Enabled { get; set; }

    public string? Icon { get; set; }

    public string? Wording { get; set; }

    public string? WordingDomain { get; set; }
}
