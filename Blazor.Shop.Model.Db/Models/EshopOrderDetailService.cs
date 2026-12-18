#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderDetailService
{
    public long IdOrderDetailService { get; set; }
    public long IdOrderDetailParent { get; set; }
    public long IdOrderDetailServiceLine { get; set; }
    public long IdProductService { get; set; }
    public int? DurationMonths { get; set; }
    public int Quantity { get; set; }
    public string ServiceName { get; set; } = null!;
    public string? Terms { get; set; }
    public DateTime DateAdd { get; set; }
    public virtual EshopOrderDetail OrderDetailParent { get; set; } = null!;
    public virtual EshopOrderDetail OrderDetailServiceLine { get; set; } = null!;
    public virtual EshopProductService ProductService { get; set; } = null!;
    public virtual ICollection<EshopProductWarranty> ProductWarranties { get; set; } = new List<EshopProductWarranty>();
}
