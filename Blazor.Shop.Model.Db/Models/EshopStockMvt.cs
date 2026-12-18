using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopStockMvt
{
    public long IdStockMvt { get; set; }

    public int IdStock { get; set; }

    public int? IdOrder { get; set; }

    public int? IdSupplyOrder { get; set; }

    public int IdStockMvtReason { get; set; }

    public int IdEmployee { get; set; }

    public string? EmployeeLastname { get; set; }

    public string? EmployeeFirstname { get; set; }

    public long PhysicalQuantity { get; set; }

    public DateTime DateAdd { get; set; }

    public short Sign { get; set; }

    public decimal? PriceTe { get; set; }

    public decimal? LastWa { get; set; }

    public decimal? CurrentWa { get; set; }

    public long? Referer { get; set; }

    public long? IdStockTransferShipmentDetail { get; set; }

    public long? IdStockTransferReceiptDetail { get; set; }

    public long? IdStockReservation { get; set; }
}
