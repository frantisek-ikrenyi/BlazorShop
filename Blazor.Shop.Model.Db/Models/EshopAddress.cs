using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAddress
{
    public long IdAddress { get; set; }

    public long IdCountry { get; set; }

    public long? IdState { get; set; }

    public long IdCustomer { get; set; }

    public long IdManufacturer { get; set; }

    public long IdSupplier { get; set; }

    public long IdWarehouse { get; set; }

    public string Alias { get; set; } = null!;

    public string? Company { get; set; }

    public string Lastname { get; set; } = null!;

    public string Firstname { get; set; } = null!;

    public string Address1 { get; set; } = null!;

    public string? Address2 { get; set; }

    public string? Postcode { get; set; }

    public string City { get; set; } = null!;

    public string? Other { get; set; }

    public string? Phone { get; set; }

    public string? PhoneMobile { get; set; }

    public string? VatNumber { get; set; }

    public string? Dni { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public byte Active { get; set; }

    public byte Deleted { get; set; }
}
