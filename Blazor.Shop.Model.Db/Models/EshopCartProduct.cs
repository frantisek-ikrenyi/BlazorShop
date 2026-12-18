using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCartProduct
{
    public string IdCart { get; set; }

    public long IdProduct { get; set; }

    public long IdAddressDelivery { get; set; }

    public long IdShop { get; set; }

    public long IdProductAttribute { get; set; }

    public long IdCustomization { get; set; }

    public long Quantity { get; set; }

    public DateTime DateAdd { get; set; }

    public string IdCartLine { get; set; } = Guid.NewGuid().ToString();
}
