using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopWarehouseProductLocation
{
    public long IdWarehouseProductLocation { get; set; }

    public long IdProduct { get; set; }

    public long IdProductAttribute { get; set; }

    public long IdWarehouse { get; set; }

    public string? Location { get; set; }
}
