using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopManufacturer
{
    public long IdManufacturer { get; set; }

    public string Name { get; set; } = null!;

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public short Active { get; set; }
}
