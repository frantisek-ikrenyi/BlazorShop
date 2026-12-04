using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSpecificPriceRuleConditionGroup
{
    public long IdSpecificPriceRuleConditionGroup { get; set; }

    public long IdSpecificPriceRule { get; set; }
}
