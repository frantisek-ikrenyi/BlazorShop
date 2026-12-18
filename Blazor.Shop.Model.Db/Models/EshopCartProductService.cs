#nullable enable
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartProductService
{
    public long IdCartProductService { get; set; }
    public string IdCart { get; set; } = null!;
    public String IdParentCartLine { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceTaxExcl { get; set; }
    public decimal UnitPriceTaxIncl { get; set; }
    public DateTime DateAdd { get; set; }
    public DateTime DateUpd { get; set; }
    public virtual EshopProductServiceLink ProductServiceLink { get; set; } = null!;
    public virtual EshopCartProduct ParentLine { get; set; } = null!;

}
