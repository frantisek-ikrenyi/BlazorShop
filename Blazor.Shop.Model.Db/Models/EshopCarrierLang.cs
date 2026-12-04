using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCarrierLang
{
    public long IdCarrier { get; set; }

    public long IdShop { get; set; }

    public long IdLang { get; set; }

    public string? Delay { get; set; }
}
