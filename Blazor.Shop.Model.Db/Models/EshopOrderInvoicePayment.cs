using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderInvoicePayment
{
    public long IdOrderInvoice { get; set; }

    public long IdOrderPayment { get; set; }

    public long IdOrder { get; set; }
}
