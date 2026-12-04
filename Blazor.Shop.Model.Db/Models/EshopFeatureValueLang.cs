using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopFeatureValueLang
{
    public long IdFeatureValue { get; set; }

    public long IdLang { get; set; }

    public string? Value { get; set; }
}
