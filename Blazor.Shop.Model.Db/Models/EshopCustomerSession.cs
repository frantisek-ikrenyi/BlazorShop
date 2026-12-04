using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomerSession
{
    public long IdCustomerSession { get; set; }

    public long? IdCustomer { get; set; }

    public string? Token { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
