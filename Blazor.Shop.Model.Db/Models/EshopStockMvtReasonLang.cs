using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStockMvtReasonLang
{
    public long IdStockMvtReason { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;
}
