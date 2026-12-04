using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Product;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Services.Product
{
    public class ProductTabService : IProductTabService
    {
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public ProductTabService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<ProductTab?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(cancellationToken);
            ProductTab tab = new ProductTab();
            if (_db != null)
            {
                tab.productTab = _db.EshopProductsProductTabs.FirstOrDefault(p => p.Id == id);
                if (tab.productTab != null)
                {
                    tab.productTabLangs = await _db.EshopProductTabLangs.Where(t => t.TabId == tab.productTab.Id).ToListAsync();
                }
            }
            return tab;
        }

        public async Task<string> CreateAsync(ProductTab productTab, CancellationToken cancellationToken = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var result = string.Empty;
            if (productTab != null && productTab.productTab != null)
            {
                _db.EshopProductsProductTabs.Add(productTab.productTab);
                _db.EshopProductTabLangs.AddRange(productTab.productTabLangs);
                _db.SaveChanges();
                if (productTab.productTab.Id != null)
                {
                    result = productTab.productTab.Id;
                }
            }
            return result;
        }

        public async Task UpdateAsync(ProductTab productTab, CancellationToken cancellationToken = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (productTab != null && productTab.productTab != null)
            {
                var dbTab = _db.EshopProductsProductTabs.FirstOrDefault(p => p.Id == productTab.productTab.Id);
                if (dbTab != null)
                {
                    dbTab.Name = productTab.productTab.Name;
                    dbTab.IdProduct = productTab.productTab.IdProduct;
                    dbTab.IdCategory = productTab.productTab.IdCategory;
                    dbTab.Position = productTab.productTab.Position;

                    var dbTabLangs = _db.EshopProductTabLangs.Where(t => t.TabId == productTab.productTab.Id).ToList();

                    foreach (var lang in productTab.productTabLangs)
                    {
                        var dbTabLang = dbTabLangs.FirstOrDefault(t => t.TabId == lang.TabId && t.LangId == lang.LangId);
                        if (dbTabLang != null)
                        {
                            dbTabLang.Title = lang.Title;
                            dbTabLang.Text = lang.Text;
                        }
                        else
                        {
                            _db.EshopProductTabLangs.Add(lang);
                        }
                    }

                    _db.SaveChanges();
                }
            }
        }
    }
}
