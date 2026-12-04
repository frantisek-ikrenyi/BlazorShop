using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTagCount
{
    public long IdGroup { get; set; }

    public long IdTag { get; set; }

    public long IdLang { get; set; }

    public long IdShop { get; set; }

    public long Counter { get; set; }
}
