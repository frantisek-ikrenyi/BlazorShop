using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class CartItem
    {
        public EshopCartProduct Item { get; set; }

        public EshopTax Tax { get; set; }

        public Dictionary<String,String> ProductNames { get; set; }
        public String ImageUrl { get; set; }

        public List<Stock> StockInfo { get; set; }

        public List<RelatedProduct> RelatedProducts { get; set; }

        public List<ProductServiceOption> AvailableServices { get; set; }

        public CartLineServices SelectedServices { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal ProductUnitPrice { get; set; }
    }
}
