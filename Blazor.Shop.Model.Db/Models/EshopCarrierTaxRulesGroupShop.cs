using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCarrierTaxRulesGroupShop
{
    public long IdCarrier { get; set; }

    public long IdTaxRulesGroup { get; set; }

    public long IdShop { get; set; }
}
