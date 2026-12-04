using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderHistory
{
    public long IdOrderHistory { get; set; }

    public long IdEmployee { get; set; }

    public long IdOrder { get; set; }

    public long IdOrderState { get; set; }

    public DateTime DateAdd { get; set; }
}
