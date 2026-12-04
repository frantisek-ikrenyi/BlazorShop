using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCurrency
{
    public long IdCurrency { get; set; }

    public string Name { get; set; } = null!;

    public string IsoCode { get; set; } = null!;

    public string? NumericIsoCode { get; set; }

    public int Precision { get; set; }

    public decimal ConversionRate { get; set; }

    public byte Deleted { get; set; }

    public byte Active { get; set; }

    public byte Unofficial { get; set; }

    public byte Modified { get; set; }
}
