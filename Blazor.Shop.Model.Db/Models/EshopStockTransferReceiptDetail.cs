using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;


namespace Blazor.Shop.Model.Db.Models
{
   public class EshopStockTransferReceiptDetail
    {
        public long IdStockTransferReceiptDetail { get; set; }
        public long IdStockTransferReceipt { get; set; }
        public long IdStockTransferShipmentDetail   { get; set; }
        public long IdStock   { get; set; }
        public int QuantityReceived { get; set; }
        public int QuantityDamaged   { get; set; }
        public int QuantityLost { get; set; }
        public String Note { get; set; }
        public DateTime DateAdd { get; set; }
    }
}
