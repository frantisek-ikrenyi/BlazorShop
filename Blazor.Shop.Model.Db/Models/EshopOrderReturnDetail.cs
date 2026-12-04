using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderReturnDetail
{
    public long IdOrderReturn { get; set; }

    public long IdOrderDetail { get; set; }

    public long IdCustomization { get; set; }

    public long ProductQuantity { get; set; }
}
