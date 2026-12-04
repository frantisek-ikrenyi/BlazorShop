using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomerMessage
{
    public long IdCustomerMessage { get; set; }

    public int? IdCustomerThread { get; set; }

    public long? IdEmployee { get; set; }

    public long? IdProduct { get; set; }

    public string Message { get; set; } = null!;

    public string? FileName { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public short Private { get; set; }

    public short Read { get; set; }
}
