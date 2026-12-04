using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSpecificPriceRuleCondition
{
    public long IdSpecificPriceRuleCondition { get; set; }

    public long IdSpecificPriceRuleConditionGroup { get; set; }

    public string Type { get; set; } = null!;

    public string Value { get; set; } = null!;
}
