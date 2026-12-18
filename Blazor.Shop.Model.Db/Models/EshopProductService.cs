#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductService
{
    public long IdProductService { get; set; }
    public long IdServiceType { get; set; }
    public int? DurationMonths { get; set; }
    public ServicePricingType PricingType { get; set; } = ServicePricingType.FixedPrice;
    public decimal? Percentage { get; set; }
    public bool AllowStandalone { get; set; }
    public ServiceQuantityMode QuantityMode { get; set; } = ServiceQuantityMode.PerProductUnit;
    public bool RequiresSerialNumber { get; set; }
    public bool Active { get; set; } = true;
    public DateTime DateAdd { get; set; }
    public DateTime DateUpd { get; set; }
    public virtual EshopServiceType ServiceType { get; set; } = null!;
    public virtual ICollection<EshopProductServiceLink> ProductServiceLinks { get; set; } = new List<EshopProductServiceLink>();
    public virtual ICollection<EshopProductServiceShop> ProductServiceShops { get; set; } = new List<EshopProductServiceShop>();
    public virtual ICollection<EshopOrderDetailService> OrderDetailServices { get; set; } = new List<EshopOrderDetailService>();
}
