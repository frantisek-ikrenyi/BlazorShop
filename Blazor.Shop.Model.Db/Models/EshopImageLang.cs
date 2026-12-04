using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopImageLang
{
    public long IdImage { get; set; }

    public long IdLang { get; set; }

    public string? Legend { get; set; }
}
