using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model
{
    public class RelatedProduct
    {
        public EshopProduct Product { get; set; }

        public List<EshopProductLang> Names { get; set; }

        public String ImageUrl { get; set; }

        public EshopTax Tax { get; set; }

        public List<Stock> StockInfo { get; set; }

        public bool Checked { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal ProductUnitPrice { get; set; }
    }
}
