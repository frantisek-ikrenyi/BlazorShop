using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrderStateLang
{
    public long IdSupplyOrderState { get; set; }

    public long IdLang { get; set; }

    public string? Name { get; set; }
}
