#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopServiceTypeLang
{
    public long IdServiceType { get; set; }
    public long IdLang { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public virtual EshopServiceType ServiceType { get; set; } = null!;
    public virtual EshopLang Lang { get; set; } = null!;
}
