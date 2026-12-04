using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderCartRule
{
    public long IdOrderCartRule { get; set; }

    public long IdOrder { get; set; }

    public long IdCartRule { get; set; }

    public long? IdOrderInvoice { get; set; }

    public string Name { get; set; } = null!;

    public decimal Value { get; set; }

    public decimal ValueTaxExcl { get; set; }

    public short FreeShipping { get; set; }

    public byte Deleted { get; set; }
}
