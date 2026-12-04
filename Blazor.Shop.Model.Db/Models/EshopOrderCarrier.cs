using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderCarrier
{
    public int IdOrderCarrier { get; set; }

    public long IdOrder { get; set; }

    public long IdCarrier { get; set; }

    public long? IdOrderInvoice { get; set; }

    public decimal? Weight { get; set; }

    public decimal? ShippingCostTaxExcl { get; set; }

    public decimal? ShippingCostTaxIncl { get; set; }

    public string? TrackingNumber { get; set; }

    public DateTime DateAdd { get; set; }
}
