using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductTag
{
    public long IdProduct { get; set; }

    public long IdTag { get; set; }

    public long IdLang { get; set; }
}
