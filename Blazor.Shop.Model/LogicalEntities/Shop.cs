using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Shop
    {
        public EshopShop ShopInfo { get; set; }
        public EshopShopGroup ShopGroup { get; set; }
        public EshopShopUrl ShopUrl { get; set; }

    }
}
