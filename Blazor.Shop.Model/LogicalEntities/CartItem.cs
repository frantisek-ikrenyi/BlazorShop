using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class CartItem
    {
        public EshopCartProduct Item { get; set; }
        public Dictionary<String,String> ProductNames { get; set; }
    }
}
