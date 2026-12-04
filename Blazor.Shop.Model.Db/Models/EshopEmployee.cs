using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopEmployee
{
    public long IdEmployee { get; set; }

    public long IdProfile { get; set; }

    public long IdLang { get; set; }

    public string Lastname { get; set; } = null!;

    public string Firstname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Passwd { get; set; } = null!;

    public DateTime LastPasswdGen { get; set; }

    public DateOnly? StatsDateFrom { get; set; }

    public DateOnly? StatsDateTo { get; set; }

    public DateOnly? StatsCompareFrom { get; set; }

    public DateOnly? StatsCompareTo { get; set; }

    public long StatsCompareOption { get; set; }

    public string? PreselectDateRange { get; set; }

    public string? BoColor { get; set; }

    public string? BoTheme { get; set; }

    public string? BoCss { get; set; }

    public long DefaultTab { get; set; }

    public long BoWidth { get; set; }

    public short BoMenu { get; set; }

    public byte Active { get; set; }

    public byte? Optin { get; set; }

    public long IdLastOrder { get; set; }

    public long IdLastCustomerMessage { get; set; }

    public long IdLastCustomer { get; set; }

    public DateOnly? LastConnectionDate { get; set; }

    public string? ResetPasswordToken { get; set; }

    public DateTime? ResetPasswordValidity { get; set; }

    public byte HasEnabledGravatar { get; set; }
}
