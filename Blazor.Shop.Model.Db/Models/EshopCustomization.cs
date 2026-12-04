using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomization
{
    public long IdCustomization { get; set; }

    public long IdProductAttribute { get; set; }

    public long IdAddressDelivery { get; set; }

    public long IdCart { get; set; }

    public int IdProduct { get; set; }

    public int Quantity { get; set; }

    public int QuantityRefunded { get; set; }

    public int QuantityReturned { get; set; }

    public byte InCart { get; set; }
}
