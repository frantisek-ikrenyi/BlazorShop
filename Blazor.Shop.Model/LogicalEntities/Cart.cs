using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Cart
    {
        public EshopCart CartInfo { get; set; }
        public List<CartRule> CartRules { get; set; }
        public List<CartItem> Products { get; set; }

    }
}
