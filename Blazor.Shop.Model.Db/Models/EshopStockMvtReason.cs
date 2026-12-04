using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStockMvtReason
{
    public long IdStockMvtReason { get; set; }

    public short Sign { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public byte Deleted { get; set; }
}
