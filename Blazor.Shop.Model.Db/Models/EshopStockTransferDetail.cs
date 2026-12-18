using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferDetail
    {
        public long IdStockTransferDetail { get; set; }
        public long IdStockTransfer { get; set; }
        public long IdProduct { get; set; }
        public long IdProductAttribute { get; set; } 
        public String Reference { get; set; }
        public String ProductName { get; set; }
        public String Ean13 { get; set; }
        public int Quantity { get; set; } 
        public int QuantityApproved { get; set; }
        public int QuantityCancelled { get; set; }
        public decimal UnitCost { get; set; }
        public String Note { get; set; }
        public DateTime DateAdd { get; set; }
        public DateTime DateUpd  { get; set; }
    }
}
