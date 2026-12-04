using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttributeLang
{
    public int IdAttribute { get; set; }

    public int IdLang { get; set; }

    public string Name { get; set; } = null!;
}
