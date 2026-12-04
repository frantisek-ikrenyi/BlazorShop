using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMessage
{
    public long IdMessage { get; set; }

    public long? IdCart { get; set; }

    public long IdCustomer { get; set; }

    public long? IdEmployee { get; set; }

    public long IdOrder { get; set; }

    public string Message { get; set; } = null!;

    public byte Private { get; set; }

    public DateTime DateAdd { get; set; }
}
