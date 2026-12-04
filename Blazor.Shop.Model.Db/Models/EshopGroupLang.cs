using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopGroupLang
{
    public long IdGroup { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;
}
