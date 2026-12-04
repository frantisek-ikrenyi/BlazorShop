using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderInvoiceTax
{
    public int IdOrderInvoice { get; set; }

    public string Type { get; set; } = null!;

    public int IdTax { get; set; }

    public decimal Amount { get; set; }
}
