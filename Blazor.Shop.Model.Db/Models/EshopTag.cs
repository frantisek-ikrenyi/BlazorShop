using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTag
{
    public long IdTag { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;
}
