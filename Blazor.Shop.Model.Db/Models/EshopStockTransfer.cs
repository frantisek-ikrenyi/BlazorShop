using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransfer
    {
        public long IdStockTransfer { get; set; }
        public String Reference { get; set; }
        public long IdWarehouseFrom { get; set; }
        public long IdWarehouseTo { get; set; }
        public long IdStockTransferState { get; set; }
        public long IdEmployee { get; set; }
        public long IdEmployeeApproved { get; set; }
        public long IdCurrency { get; set; }
        public short Priority { get; set; }
        public DateTime DateExpected { get; set; }
        public DateTime DateApproved { get; set; }
        public DateTime DateCompleted { get; set; }
        public DateTime DateCancelled { get; set; }
        public String Note { get; set; }
        public long Version { get; set; }
        public DateTime DateAdd { get; set; }
        public DateTime DateUpd { get; set; }
    }
}
