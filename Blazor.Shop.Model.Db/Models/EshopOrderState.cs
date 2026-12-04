using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderState
{
    public long IdOrderState { get; set; }

    public byte? Invoice { get; set; }

    public byte SendEmail { get; set; }

    public string? ModuleName { get; set; }

    public string? Color { get; set; }

    public byte Unremovable { get; set; }

    public byte Hidden { get; set; }

    public short Logable { get; set; }

    public byte Delivery { get; set; }

    public byte Shipped { get; set; }

    public byte Paid { get; set; }

    public byte PdfInvoice { get; set; }

    public byte PdfDelivery { get; set; }

    public byte Deleted { get; set; }
}
