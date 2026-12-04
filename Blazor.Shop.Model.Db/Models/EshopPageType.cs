using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopPageType
{
    public long IdPageType { get; set; }

    public string Name { get; set; } = null!;
}
