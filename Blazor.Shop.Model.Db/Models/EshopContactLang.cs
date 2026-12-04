using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopContactLang
{
    public long IdContact { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }
}
