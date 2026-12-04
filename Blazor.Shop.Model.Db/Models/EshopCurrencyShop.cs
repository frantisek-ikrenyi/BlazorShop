using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCurrencyShop
{
    public long IdCurrency { get; set; }

    public long IdShop { get; set; }

    public decimal ConversionRate { get; set; }
}
