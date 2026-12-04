using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderSlip
{
    public long IdOrderSlip { get; set; }

    public decimal ConversionRate { get; set; }

    public long IdCustomer { get; set; }

    public long IdOrder { get; set; }

    public decimal? TotalProductsTaxExcl { get; set; }

    public decimal? TotalProductsTaxIncl { get; set; }

    public decimal? TotalShippingTaxExcl { get; set; }

    public decimal? TotalShippingTaxIncl { get; set; }

    public byte ShippingCost { get; set; }

    public decimal Amount { get; set; }

    public decimal ShippingCostAmount { get; set; }

    public short Partial { get; set; }

    public byte OrderSlipType { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
