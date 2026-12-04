using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomerThread
{
    public long IdCustomerThread { get; set; }

    public long IdShop { get; set; }

    public long IdLang { get; set; }

    public long IdContact { get; set; }

    public long? IdCustomer { get; set; }

    public long? IdOrder { get; set; }

    public long? IdProduct { get; set; }

    public string Status { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Token { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
