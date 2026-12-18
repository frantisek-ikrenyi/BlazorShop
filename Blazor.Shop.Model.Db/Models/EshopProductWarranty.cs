#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductWarranty
{
    public long IdProductWarranty { get; set; }
    public long? IdOrderDetailService { get; set; }
    public long IdOrderDetail { get; set; }
    public long IdCustomer { get; set; }
    public string? SerialNumber { get; set; }
    public string WarrantyNumber { get; set; } = null!;
    public WarrantyType WarrantyType { get; set; } = WarrantyType.Standard;
    public DateTime DateStart { get; set; }
    public DateTime DateEnd { get; set; }
    public WarrantyStatus Status { get; set; } = WarrantyStatus.Pending;
    public DateTime DateAdd { get; set; }
    public DateTime DateUpd { get; set; }
    public virtual EshopOrderDetailService? OrderDetailService { get; set; }
    public virtual EshopOrderDetail OrderDetail { get; set; } = null!;
    public virtual EshopCustomer Customer { get; set; } = null!;
    public virtual ICollection<EshopWarrantyClaim> WarrantyClaims { get; set; } = new List<EshopWarrantyClaim>();
}
