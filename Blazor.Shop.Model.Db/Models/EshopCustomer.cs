using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomer
{
    public long IdCustomer { get; set; }

    public long IdShopGroup { get; set; }

    public long IdShop { get; set; }

    public long IdGender { get; set; }

    public long IdDefaultGroup { get; set; }

    public long? IdLang { get; set; }

    public long IdRisk { get; set; }

    public string? Company { get; set; }

    public string? Siret { get; set; }

    public string? Ape { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Passwd { get; set; } = null!;

    public DateTime LastPasswdGen { get; set; }

    public DateOnly? Birthday { get; set; }

    public byte Newsletter { get; set; }

    public string? IpRegistrationNewsletter { get; set; }

    public DateTime? NewsletterDateAdd { get; set; }

    public byte Optin { get; set; }

    public string? Website { get; set; }

    public decimal OutstandingAllowAmount { get; set; }

    public byte ShowPublicPrices { get; set; }

    public long MaxPaymentDays { get; set; }

    public string SecureKey { get; set; } = null!;

    public string? Note { get; set; }

    public byte Active { get; set; }

    public short IsGuest { get; set; }

    public short Deleted { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public string? ResetPasswordToken { get; set; }

    public DateTime? ResetPasswordValidity { get; set; }

    public string? AspNetUserId { get; set; }
}
