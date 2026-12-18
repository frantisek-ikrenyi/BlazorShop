using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferHistory
    {
        public long IdStockTransferHistory { get; set; }
        public long IdStockTransfer { get; set; }
        public long IdStockTransferState { get; set; }
        public long IdEmployee { get; set; }
        public String Note { get; set; }
        public DateTime DateAdd { get; set; }
    }
}
