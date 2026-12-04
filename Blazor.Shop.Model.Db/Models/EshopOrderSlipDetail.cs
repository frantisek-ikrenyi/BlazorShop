using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderSlipDetail
{
    public long IdOrderSlip { get; set; }

    public long IdOrderDetail { get; set; }

    public long ProductQuantity { get; set; }

    public decimal? UnitPriceTaxExcl { get; set; }

    public decimal? UnitPriceTaxIncl { get; set; }

    public decimal? TotalPriceTaxExcl { get; set; }

    public decimal? TotalPriceTaxIncl { get; set; }

    public decimal? AmountTaxExcl { get; set; }

    public decimal? AmountTaxIncl { get; set; }
}
