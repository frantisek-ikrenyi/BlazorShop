using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomizationFieldLang
{
    public long IdCustomizationField { get; set; }

    public long IdLang { get; set; }

    public long IdShop { get; set; }

    public string Name { get; set; } = null!;
}
