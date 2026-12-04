using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrderReceiptHistory
{
    public long IdSupplyOrderReceiptHistory { get; set; }

    public long IdSupplyOrderDetail { get; set; }

    public long IdEmployee { get; set; }

    public string? EmployeeLastname { get; set; }

    public string? EmployeeFirstname { get; set; }

    public long IdSupplyOrderState { get; set; }

    public long Quantity { get; set; }

    public DateTime DateAdd { get; set; }
}
