using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopGroup
{
    public long IdGroup { get; set; }

    public decimal Reduction { get; set; }

    public short PriceDisplayMethod { get; set; }

    public byte ShowPrices { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
