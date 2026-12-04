using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAddressFormat
{
    public long IdCountry { get; set; }

    public string Format { get; set; } = null!;
}
