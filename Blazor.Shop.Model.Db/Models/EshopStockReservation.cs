using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockReservation
    {
        public long IdStockReservation { get; set; }
        public long IdStock { get; set; }
        public long IdStockTransferDetail { get; set; }
        public long IdOrderDetail { get; set; }
        public int Quantity { get; set; }
        public int QuantityConsumed { get; set; }
        public int QuantityReleased { get; set; }
        public DateTime DateExpiration { get; set; }
        public long Version { get; set; }
        public DateTime DateAdd { get; set; }
        public DateTime DateUpd { get; set; }
    }
}
