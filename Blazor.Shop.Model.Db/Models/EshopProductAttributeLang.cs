using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductAttributeLang
{
    public long IdProductAttribute { get; set; }

    public long IdLang { get; set; }

    public string? AvailableNow { get; set; }

    public string? AvailableLater { get; set; }
}
