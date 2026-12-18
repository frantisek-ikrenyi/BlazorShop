using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Warehouse
    {
        public EshopWarehouse WarehouseInfo { get; set; }
        public List<EshopWarehouseShop> WarehouseShops { get; set; }
        public List<EshopWarehouseCarrier> WarehousCarriers { get; set; }
        public List<EshopWarehouseProductLocation> ProductLocations { get; set; }
    }
}
