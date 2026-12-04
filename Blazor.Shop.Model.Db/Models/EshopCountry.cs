using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCountry
{
    public long IdCountry { get; set; }

    public long IdZone { get; set; }

    public long IdCurrency { get; set; }

    public string IsoCode { get; set; } = null!;

    public int CallPrefix { get; set; }

    public byte Active { get; set; }

    public short ContainsStates { get; set; }

    public short NeedIdentificationNumber { get; set; }

    public short NeedZipCode { get; set; }

    public string ZipCodeFormat { get; set; } = null!;

    public short DisplayTaxLabel { get; set; }
}
