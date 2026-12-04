using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSpecificPrice
{
    public long IdSpecificPrice { get; set; }

    public long IdSpecificPriceRule { get; set; }

    public long IdCart { get; set; }

    public long IdProduct { get; set; }

    public long IdShop { get; set; }

    public long IdShopGroup { get; set; }

    public long IdCurrency { get; set; }

    public long IdCountry { get; set; }

    public long IdGroup { get; set; }

    public long IdCustomer { get; set; }

    public long IdProductAttribute { get; set; }

    public decimal Price { get; set; }

    public int FromQuantity { get; set; }

    public decimal Reduction { get; set; }

    public short ReductionTax { get; set; }

    public string ReductionType { get; set; } = null!;

    public DateTime From { get; set; }

    public DateTime To { get; set; }
}
