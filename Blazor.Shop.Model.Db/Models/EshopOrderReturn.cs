using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderReturn
{
    public long IdOrderReturn { get; set; }

    public long IdCustomer { get; set; }

    public long IdOrder { get; set; }

    public byte State { get; set; }

    public string Question { get; set; } = null!;

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
