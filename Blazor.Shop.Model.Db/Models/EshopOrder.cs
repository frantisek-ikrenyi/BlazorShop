using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrder
{
    public long IdOrder { get; set; }

    public string? Reference { get; set; }

    public long IdShopGroup { get; set; }

    public long IdShop { get; set; }

    public long IdCarrier { get; set; }

    public long IdLang { get; set; }

    public long IdCustomer { get; set; }

    public long IdCart { get; set; }

    public long IdCurrency { get; set; }

    public long IdAddressDelivery { get; set; }

    public long IdAddressInvoice { get; set; }

    public long CurrentState { get; set; }

    public string SecureKey { get; set; } = null!;

    public string Payment { get; set; } = null!;

    public decimal ConversionRate { get; set; }

    public string? Module { get; set; }

    public byte Recyclable { get; set; }

    public byte Gift { get; set; }

    public string? GiftMessage { get; set; }

    public short MobileTheme { get; set; }

    public decimal TotalDiscounts { get; set; }

    public decimal TotalDiscountsTaxIncl { get; set; }

    public decimal TotalDiscountsTaxExcl { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal TotalPaidTaxIncl { get; set; }

    public decimal TotalPaidTaxExcl { get; set; }

    public decimal TotalPaidReal { get; set; }

    public decimal TotalProducts { get; set; }

    public decimal TotalProductsWt { get; set; }

    public decimal TotalShipping { get; set; }

    public decimal TotalShippingTaxIncl { get; set; }

    public decimal TotalShippingTaxExcl { get; set; }

    public decimal CarrierTaxRate { get; set; }

    public decimal TotalWrapping { get; set; }

    public decimal TotalWrappingTaxIncl { get; set; }

    public decimal TotalWrappingTaxExcl { get; set; }

    public short RoundMode { get; set; }

    public short RoundType { get; set; }

    public long InvoiceNumber { get; set; }

    public long DeliveryNumber { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime DeliveryDate { get; set; }

    public long Valid { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public string? Note { get; set; }

    public string? SessionId { get; set; }

    public string? GwSessionId { get; set; }
}
