using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartRule
{
    public long IdCartRule { get; set; }

    public long IdCustomer { get; set; }

    public DateTime DateFrom { get; set; }

    public DateTime DateTo { get; set; }

    public string? Description { get; set; }

    public long Quantity { get; set; }

    public long QuantityPerUser { get; set; }

    public long Priority { get; set; }

    public byte PartialUse { get; set; }

    public string Code { get; set; } = null!;

    public decimal MinimumAmount { get; set; }

    public short MinimumAmountTax { get; set; }

    public long MinimumAmountCurrency { get; set; }

    public short MinimumAmountShipping { get; set; }

    public byte CountryRestriction { get; set; }

    public byte CarrierRestriction { get; set; }

    public byte GroupRestriction { get; set; }

    public byte CartRuleRestriction { get; set; }

    public byte ProductRestriction { get; set; }

    public byte ShopRestriction { get; set; }

    public short FreeShipping { get; set; }

    public decimal ReductionPercent { get; set; }

    public decimal ReductionAmount { get; set; }

    public byte ReductionTax { get; set; }

    public long ReductionCurrency { get; set; }

    public int ReductionProduct { get; set; }

    public byte ReductionExcludeSpecial { get; set; }

    public long GiftProduct { get; set; }

    public long GiftProductAttribute { get; set; }

    public byte Highlight { get; set; }

    public byte Active { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
