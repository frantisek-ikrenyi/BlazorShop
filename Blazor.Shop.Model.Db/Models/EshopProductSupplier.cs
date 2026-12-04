using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductSupplier
{
    public long IdProductSupplier { get; set; }

    public long IdProduct { get; set; }

    public long IdProductAttribute { get; set; }

    public long IdSupplier { get; set; }

    public string? ProductSupplierReference { get; set; }

    public decimal ProductSupplierPriceTe { get; set; }

    public long IdCurrency { get; set; }
}
