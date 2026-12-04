using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderPayment
{
    public int IdOrderPayment { get; set; }

    public string? OrderReference { get; set; }

    public long IdCurrency { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public decimal ConversionRate { get; set; }

    public string? TransactionId { get; set; }

    public string? CardNumber { get; set; }

    public string? CardBrand { get; set; }

    public string? CardExpiration { get; set; }

    public string? CardHolder { get; set; }

    public DateTime DateAdd { get; set; }

    public int? IdEmployee { get; set; }
}
