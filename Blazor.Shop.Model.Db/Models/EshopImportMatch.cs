using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopImportMatch
{
    public int IdImportMatch { get; set; }

    public string Name { get; set; } = null!;

    public string Match { get; set; } = null!;

    public int Skip { get; set; }
}
