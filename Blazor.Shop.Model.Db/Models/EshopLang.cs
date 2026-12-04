using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopLang
{
    public int IdLang { get; set; }

    public string Name { get; set; } = null!;

    public short Active { get; set; }

    public string IsoCode { get; set; } = null!;

    public string LanguageCode { get; set; } = null!;

    public string Locale { get; set; } = null!;

    public string DateFormatLite { get; set; } = null!;

    public string DateFormatFull { get; set; } = null!;

    public short IsRtl { get; set; }
}
