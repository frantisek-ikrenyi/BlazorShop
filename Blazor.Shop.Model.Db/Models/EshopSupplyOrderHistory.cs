using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrderHistory
{
    public long IdSupplyOrderHistory { get; set; }

    public long IdSupplyOrder { get; set; }

    public long IdEmployee { get; set; }

    public string? EmployeeLastname { get; set; }

    public string? EmployeeFirstname { get; set; }

    public long IdState { get; set; }

    public DateTime DateAdd { get; set; }
}
