using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSearchEngine
{
    public long IdSearchEngine { get; set; }

    public string Server { get; set; } = null!;

    public string Getvar { get; set; } = null!;
}
