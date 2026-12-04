using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Shop;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Shop
{
    public class ShopService : IShopService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;
        public ShopService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Shop>> GetShops(CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var shopList = new List<Blazor.Shop.Model.LogicalEntities.Shop>();
            var shops = dbContext.EshopShops.Where(t => t.Active == 1).ToList();
            var shopGroups = dbContext.EshopShopGroups.Where(t=>t.Active == 1).ToList();
            var shopUrls = dbContext.EshopShopUrls.Where(t=>t.Active==1).ToList();

            foreach (var s in shops)
            {

                Blazor.Shop.Model.LogicalEntities.Shop shp = new Model.LogicalEntities.Shop();
                shp.ShopInfo = s;
                shp.ShopGroup = shopGroups.FirstOrDefault(t => t.IdShopGroup == s.IdShopGroup);
                shp.ShopUrl = shopUrls.FirstOrDefault(t => t.IdShop == s.IdShop);
                shopList.Add(shp);
            }
            return shopList;
        }
    }
}
