#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopServiceType
{
    public long IdServiceType { get; set; }
    public string Code { get; set; } = null!;
    public bool Active { get; set; } = true;
    public int Position { get; set; }
    public DateTime DateAdd { get; set; }
    public DateTime DateUpd { get; set; }
    public virtual ICollection<EshopServiceTypeLang> ServiceTypeLangs { get; set; } = new List<EshopServiceTypeLang>();
    public virtual ICollection<EshopProductService> ProductServices { get; set; } = new List<EshopProductService>();
}
