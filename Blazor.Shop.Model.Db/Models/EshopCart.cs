using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCart
{
    public string IdCart { get; set; }

    public long IdShopGroup { get; set; }

    public long IdShop { get; set; }

    public long IdCarrier { get; set; }

    public string DeliveryOption { get; set; } = null!;

    public long IdLang { get; set; }

    public long IdAddressDelivery { get; set; }

    public long IdAddressInvoice { get; set; }

    public long IdCurrency { get; set; }

    public long IdCustomer { get; set; }

    public long IdGuest { get; set; }

    public string SecureKey { get; set; } = null!;

    public byte Recyclable { get; set; }

    public byte Gift { get; set; }

    public string? GiftMessage { get; set; }

    public short MobileTheme { get; set; }

    public byte AllowSeperatedPackage { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public string? CheckoutSessionData { get; set; }

    public string? SessionId { get; set; }    
}
