using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Stock
    {
        public bool AdvancedStockManagement { get; set; }
        public EshopStock? StockInfo { get; set; }
        public EshopStockAvailable? StockAvailable { get; set; }

        public Warehouse? Warehouse { get; set; }
        public List<StockMovement> StockMovements { get; set; }
    }

    public class StockMovement
    {
        public EshopStockMvt Movement { get; set; }

        public StockMovementReason? MovementReason { get; set; }
        
    }

    public class StockMovementReason
    {
        public EshopStockMvtReason Reason { get; set; }
        public List<EshopStockMvtReasonLang> Names { get; set; }
    }
}
