using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopState
{
    public long IdState { get; set; }

    public long IdCountry { get; set; }

    public long IdZone { get; set; }

    public string Name { get; set; } = null!;

    public string IsoCode { get; set; } = null!;

    public short TaxBehavior { get; set; }

    public short Active { get; set; }
}
