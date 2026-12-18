using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferShipment
    {
        public long IdStockTransferShipment { get; set; }
        public long IdStockTransfer { get; set; }
        public String Reference { get; set; }
        public long IdEmployee { get; set; }
        public long IdCarrier { get; set; }
        public String TrackingNumber { get; set; }
        public decimal ShippingCost { get; set; }
        public DateTime DateDispatched { get; set; }
        public DateTime DateExpected { get; set; }
        public String Note { get; set; }
        public DateTime DateAdd { get; set; }
    }
}
