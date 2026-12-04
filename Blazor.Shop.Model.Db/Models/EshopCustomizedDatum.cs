using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomizedDatum
{
    public long IdCustomization { get; set; }

    public short Type { get; set; }

    public int Index { get; set; }

    public string Value { get; set; } = null!;

    public int IdModule { get; set; }

    public decimal Price { get; set; }

    public decimal Weight { get; set; }
}
