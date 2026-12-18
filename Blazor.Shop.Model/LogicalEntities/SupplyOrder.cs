using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class SupplyOrder
    {
        public EshopSupplyOrder Order { get; set; }
        public Supplier SupplierInfo { get; set; }

        public List<SupplyOrderDetail> Details { get; set; }

        public SupplyOrderState State { get; set; } 
    }

    public class SupplyOrderDetail
    {
        public EshopSupplyOrderDetail Detail { get; set; }
        public List<EshopSupplyOrderReceiptHistory> HistoryReceipts { get; set; }
    }

    public class SupplyOrderState
    {
        public EshopSupplyOrderState State { get; set; }
        public List<EshopSupplyOrderStateLang> Names { get; set; }  
    }
}
