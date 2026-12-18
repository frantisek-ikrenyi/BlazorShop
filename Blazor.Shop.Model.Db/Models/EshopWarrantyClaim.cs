#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopWarrantyClaim
{
    public long IdWarrantyClaim { get; set; }
    public long IdProductWarranty { get; set; }
    public string ClaimNumber { get; set; } = null!;
    public WarrantyClaimStatus Status { get; set; } = WarrantyClaimStatus.Submitted;
    public string Description { get; set; } = null!;
    public string? Resolution { get; set; }
    public DateTime DateSubmitted { get; set; }
    public DateTime? DateResolved { get; set; }
    public DateTime DateAdd { get; set; }
    public DateTime DateUpd { get; set; }
    public virtual EshopProductWarranty ProductWarranty { get; set; } = null!;
}
