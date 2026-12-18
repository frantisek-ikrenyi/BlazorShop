using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;


namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferReceipt
    {
        public long IdStockTransferReceipt { get; set; }
        public long IdStockTransferShipment { get; set; }
        public String Reference { get; set; }
        public long IdEmployee { get; set; }
        public DateTime DateReceived { get; set; }
        public String Note { get; set; }
        public DateTime DateAdd { get; set; }
    }
}
