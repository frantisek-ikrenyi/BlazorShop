using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;


namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferShipmentDetail
    {
        public long IdStockTransferShipmentDetail { get; set; }
        public long IdStockTransferShipment { get; set; }
        public long IdStockTransferDetail { get; set; }
        public long IdStock { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public String BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime DateAdd { get; set; }
    }
}
