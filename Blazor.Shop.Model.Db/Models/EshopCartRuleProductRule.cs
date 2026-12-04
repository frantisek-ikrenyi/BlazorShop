using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartRuleProductRule
{
    public long IdProductRule { get; set; }

    public long IdProductRuleGroup { get; set; }

    public string Type { get; set; } = null!;
}
