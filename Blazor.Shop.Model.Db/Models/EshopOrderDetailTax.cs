using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderDetailTax
{
    public int IdOrderDetail { get; set; }

    public int IdTax { get; set; }

    public decimal UnitAmount { get; set; }

    public decimal TotalAmount { get; set; }
}
