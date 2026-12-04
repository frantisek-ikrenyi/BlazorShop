using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopWarehouse
{
    public long IdWarehouse { get; set; }

    public long IdCurrency { get; set; }

    public long IdAddress { get; set; }

    public long IdEmployee { get; set; }

    public string? Reference { get; set; }

    public string Name { get; set; } = null!;

    public string ManagementType { get; set; } = null!;

    public byte Deleted { get; set; }
}
