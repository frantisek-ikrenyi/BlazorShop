using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStoreLang
{
    public long IdStore { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string Address1 { get; set; } = null!;

    public string? Address2 { get; set; }

    public string? Hours { get; set; }

    public string? Note { get; set; }
}
