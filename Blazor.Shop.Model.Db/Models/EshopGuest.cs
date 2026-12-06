using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopGuest
{
    public long IdGuest { get; set; }

    public long? IdOperatingSystem { get; set; }

    public long? IdWebBrowser { get; set; }

    public long? IdCustomer { get; set; }

    public short? Javascript { get; set; }

    public int? ScreenResolutionX { get; set; }

    public int? ScreenResolutionY { get; set; }

    public byte? ScreenColor { get; set; }

    public short? SunJava { get; set; }

    public short? AdobeFlash { get; set; }

    public short? AdobeDirector { get; set; }

    public short? AppleQuicktime { get; set; }

    public short? RealPlayer { get; set; }

    public short? WindowsMedia { get; set; }

    public string? AcceptLanguage { get; set; }

    public short MobileTheme { get; set; }

    public required string GuestUniqueId { get; set; }
}
