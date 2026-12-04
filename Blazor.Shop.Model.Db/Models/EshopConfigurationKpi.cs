using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConfigurationKpi
{
    public long IdConfigurationKpi { get; set; }

    public long? IdShopGroup { get; set; }

    public long? IdShop { get; set; }

    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
