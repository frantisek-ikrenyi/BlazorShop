using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrder
{
    public long IdSupplyOrder { get; set; }

    public long IdSupplier { get; set; }

    public string SupplierName { get; set; } = null!;

    public long IdLang { get; set; }

    public long IdWarehouse { get; set; }

    public long IdSupplyOrderState { get; set; }

    public long IdCurrency { get; set; }

    public long IdRefCurrency { get; set; }

    public string Reference { get; set; } = null!;

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public DateTime? DateDeliveryExpected { get; set; }

    public decimal? TotalTe { get; set; }

    public decimal? TotalWithDiscountTe { get; set; }

    public decimal? TotalTax { get; set; }

    public decimal? TotalTi { get; set; }

    public decimal? DiscountRate { get; set; }

    public decimal? DiscountValueTe { get; set; }

    public short? IsTemplate { get; set; }
}
