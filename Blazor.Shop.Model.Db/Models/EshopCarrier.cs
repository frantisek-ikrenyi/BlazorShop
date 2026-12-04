using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCarrier
{
    public long IdCarrier { get; set; }

    public long IdReference { get; set; }

    public string Name { get; set; } = null!;

    public string? Url { get; set; }

    public byte Active { get; set; }

    public byte Deleted { get; set; }

    public byte ShippingHandling { get; set; }

    public byte RangeBehavior { get; set; }

    public byte IsModule { get; set; }

    public byte IsFree { get; set; }

    public byte ShippingExternal { get; set; }

    public byte NeedRange { get; set; }

    public string? ExternalModuleName { get; set; }

    public int ShippingMethod { get; set; }

    public long Position { get; set; }

    public int? MaxWidth { get; set; }

    public int? MaxHeight { get; set; }

    public int? MaxDepth { get; set; }

    public decimal? MaxWeight { get; set; }

    public int? Grade { get; set; }
}
