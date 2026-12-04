using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductSale
{
    public long IdProduct { get; set; }

    public long Quantity { get; set; }

    public long SaleNbr { get; set; }

    public DateOnly? DateUpd { get; set; }
}
