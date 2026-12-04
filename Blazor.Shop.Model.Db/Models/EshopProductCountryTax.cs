using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductCountryTax
{
    public int IdProduct { get; set; }

    public int IdCountry { get; set; }

    public int IdTax { get; set; }
}
