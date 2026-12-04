using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTranslation
{
    public int IdTranslation { get; set; }

    public int IdLang { get; set; }

    public string Key { get; set; } = null!;

    public string Translation { get; set; } = null!;

    public string Domain { get; set; } = null!;

    public string? Theme { get; set; }
}
