using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCurrencyLang
{
    public long IdCurrency { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string Symbol { get; set; } = null!;

    public string? Pattern { get; set; }
}
