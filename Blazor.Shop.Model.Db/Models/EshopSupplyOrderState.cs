using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSupplyOrderState
{
    public long IdSupplyOrderState { get; set; }

    public short DeliveryNote { get; set; }

    public short Editable { get; set; }

    public short ReceiptState { get; set; }

    public short PendingReceipt { get; set; }

    public short Enclosed { get; set; }

    public string? Color { get; set; }
}
