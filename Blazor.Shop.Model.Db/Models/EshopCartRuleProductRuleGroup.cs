using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartRuleProductRuleGroup
{
    public long IdProductRuleGroup { get; set; }

    public long IdCartRule { get; set; }

    public long Quantity { get; set; }
}
