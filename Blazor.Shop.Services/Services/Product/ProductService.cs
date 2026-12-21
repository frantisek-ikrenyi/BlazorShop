using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.PriceCalculation;
using Blazor.Shop.Services.Interfaces.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Blazor.Shop.Services.Services.Product
{
    public sealed class ProductService : IProductService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public ProductService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.Product>> GetProductsForCategory(long categoryId, long shopId, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var result = new List<Blazor.Shop.Model.LogicalEntities.Product>();
            var prods = await _db.EshopProducts.Where(t=>t.IdCategoryDefault == categoryId).ToListAsync();
            if (prods == null) return new List<Model.LogicalEntities.Product>();
            var prodIds = prods.Select(t => t.IdProduct).ToList();
            var allImages = await _db.EshopImages.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var allImageData = await _db.EshopEshopImageData
                       .Where(x => allImages.Select(i => i.IdImage).Contains(x.IdImage))
                       .ToListAsync(ct);
            var allTabs = await _db.EshopProductsProductTabs.Where(t => t.IdProduct != null && prodIds.Contains(t.IdProduct.Value)).ToListAsync(ct); ;
            var allTabLangs = await _db.EshopProductTabLangs.Where(x => allTabs.Select(t=>t.Id).Contains(x.TabId)).ToListAsync(ct);
            var eshopProductLangs = await _db.EshopProductLangs.Where(t=> prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductAttachments = await _db.EshopProductAttachments.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductShops = await _db.EshopProductShops.Where(t => t.IdShop == shopId && prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductSuppliers = await _db.EshopProductSuppliers.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductTags = await _db.EshopProductTags.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductSale = await _db.EshopProductSales.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductCarrier = await _db.EshopProductCarriers.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductCountryTax = await _db.EshopProductCountryTaxes.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct); 
            var eshopProductDownload = await _db.EshopProductDownloads.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var eshopProductGroupReductionCache = await _db.EshopProductGroupReductionCaches.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var specialActionProducts = await _db.EshopSpecificPrices.AsNoTracking().Where(t=> prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var currencyDefault = await _db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == shopId).ConfigureAwait(false);
            var taxRulesGroups = await _db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync(ct).ConfigureAwait(false);
            var taxRules = await _db.EshopTaxRules.Where(t => taxRulesGroups.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync(ct).ConfigureAwait(false);
            var taxes = await _db.EshopTaxes.Where(t => taxRules.Select(s => (long)s.IdTax).Contains(t.IdTax)).ToListAsync(ct).ConfigureAwait(false);

            var idCountryDefaultConfigration = await _db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == shopId && t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);


            foreach (var p in prods)
            {

                var eshopImages = allImages.Where(t => t.IdProduct == p.IdProduct).ToList();

                var eshopEshopImages = allImageData.Where(x => allImages.Select(i => i.IdImage).Contains(x.IdImage)).ToList();

                var countImages = eshopImages.Count();
                List<ProductImage> productImages = new List<ProductImage>();
                for (int i = 0; i < countImages; i++)
                {
                    ProductImage productImage = new ProductImage() { eshopImage = eshopImages[i], eshopEshopImage = eshopEshopImages[i] };
                    productImages.Add(productImage);
                }

                List<ProductTab> pTabs = new List<ProductTab>();
                var productTabs = allTabs.Where(t=>t.IdProduct == p.IdProduct).ToList();
                foreach (var tab in productTabs)
                {
                    ProductTab pTab = new ProductTab();
                    pTab.productTab = tab;
                    pTab.productTabLangs = allTabLangs.Where(t => t.TabId == tab.Id).ToList();
                    pTabs.Add(pTab);
                }
                long id = p.IdProduct;

                DateTime now = DateTime.UtcNow;
                DateTime dtNoValue = DateTime.MinValue;
                var candidates = specialActionProducts.Where(x =>
                            x.IdProduct == p.IdProduct &&
                            (x.IdShop == 0 ||
                             x.IdShop == shopId) &&
                            (x.IdCurrency == 0 ||
                             x.IdCurrency == currencyDefault.IdCurrency) &&
                            (x.IdCountry == 0 ||
                             x.IdCountry.ToString() == idCountryDefaultConfigration.Value) &&
                            x.IdGroup == 0 ||
                            x.IdCustomer == 0 ||
                            (x.From == dtNoValue || x.From <= now) &&
                            (x.To == dtNoValue || x.To >= now))
                        .ToList();
               
                var shopPrice = IPriceCalculationForProduct.CalculatePrice(p, candidates);
                var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == p.IdTaxRulesGroup);
                var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == p.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
                var tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
                if (tax != null)
                {
                    shopPrice = shopPrice * (1 + tax.Rate / 100);
                }

                var aggregate = new Blazor.Shop.Model.LogicalEntities.Product
                {
                    EshopProduct = p,
                    eshopProductLangs = eshopProductLangs
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductAttachments = eshopProductAttachments
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopImages = productImages,
                    eshopProductShops = eshopProductShops
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductSuppliers = eshopProductSuppliers
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductTags = eshopProductTags.Where(x => x.IdProduct == id).ToList(),
                    eshopProductSale = eshopProductSale
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductCarrier = eshopProductCarrier
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductCountryTax = eshopProductCountryTax
                    .Where(x => x.IdProduct == (int)id).ToList(), // entity uses int keys
                    eshopProductDownload = eshopProductDownload
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductGroupReductionCache = eshopProductGroupReductionCache
                    .Where(x => x.IdProduct == id).ToList(),
                    productTabs = pTabs,
                    ShopPrice = shopPrice
                };
                result.Add(aggregate);
            }
            return result;
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.Product>> GetAllProducts(long shopId, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var result = new List<Blazor.Shop.Model.LogicalEntities.Product>();
            var prods = await _db.EshopProducts.ToListAsync();
            if (prods == null) return new List<Model.LogicalEntities.Product>();
            var eshopProductLangs = await _db.EshopProductLangs.ToListAsync(ct);
            var eshopProductAttachments = await _db.EshopProductAttachments.ToListAsync(ct);
            var eshopProductShops = await _db.EshopProductShops.Where(t=>t.IdShop == shopId).ToListAsync(ct);
            var eshopProductSuppliers = await _db.EshopProductSuppliers.ToListAsync(ct);
            var eshopProductTags = await _db.EshopProductTags.ToListAsync(ct);
            var eshopProductSale = await _db.EshopProductSales.ToListAsync(ct);
            var eshopProductCarrier = await _db.EshopProductCarriers.ToListAsync(ct);
            var eshopProductCountryTax = await _db.EshopProductCountryTaxes.ToListAsync(ct);
            var eshopProductDownload = await _db.EshopProductDownloads.ToListAsync(ct);
            var eshopProductGroupReductionCache = await _db.EshopProductGroupReductionCaches.ToListAsync(ct);
            var taxRulesGroups = await _db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync(ct).ConfigureAwait(false);
            var taxRules = await _db.EshopTaxRules.Where(t => taxRulesGroups.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync(ct).ConfigureAwait(false);
            var taxes = await _db.EshopTaxes.Where(t => taxRules.Select(s => (long)s.IdTax).Contains(t.IdTax)).ToListAsync(ct).ConfigureAwait(false);

            var prodIds = prods.Select(t => t.IdProduct).ToList();
            var allImages = await _db.EshopImages.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var allImageData = await _db.EshopEshopImageData
                       .Where(x => allImages.Select(i => i.IdImage).Contains(x.IdImage))
                       .ToListAsync(ct);
            var allTabs = await _db.EshopProductsProductTabs.Where(t => t.IdProduct != null && prodIds.Contains(t.IdProduct.Value)).ToListAsync(ct); ;
            var allTabLangs = await _db.EshopProductTabLangs.Where(x => allTabs.Select(t => t.Id).Contains(x.TabId)).ToListAsync(ct);

            var specialActionProducts = await _db.EshopSpecificPrices.AsNoTracking().Where(t => prodIds.Contains(t.IdProduct)).ToListAsync(ct);
            var currencyDefault = await _db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == shopId).ConfigureAwait(false);

            var idCountryDefaultConfigration = await _db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == shopId && t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);


            foreach (var p in prods)
            {
                var eshopImages = allImages.Where(t => t.IdProduct == p.IdProduct).ToList();

                var eshopEshopImages = new List<EshopEshopImageDatum>();
                 List<ProductImage> productImages = new List<ProductImage>();
                try
                {
                    eshopEshopImages = allImageData.Where(x => eshopImages.Select(i => i.IdImage).Contains(x.IdImage)).ToList();
                    var countImages = eshopImages.Count();
                   
                    for (int i = 0; i < countImages; i++)
                    {
                        ProductImage productImage = new ProductImage() { eshopImage = eshopImages[i], eshopEshopImage = eshopEshopImages[i] };
                        productImages.Add(productImage);
                    }
                }  
                catch (ArgumentOutOfRangeException e)
                {
                    // Handle exception
                    //will be logged in the future
                }
                List<ProductTab> pTabs = new List<ProductTab>();
                var productTabs = allTabs.Where(t => t.IdProduct == p.IdProduct).ToList();
                foreach (var tab in productTabs)
                {
                    ProductTab pTab = new ProductTab();
                    pTab.productTab = tab;
                    pTab.productTabLangs = allTabLangs.Where(t => t.TabId == tab.Id).ToList();
                    pTabs.Add(pTab);
                }
                long id = p.IdProduct;


                DateTime now = DateTime.UtcNow;
                DateTime dtNoValue = DateTime.MinValue;
                var candidates = specialActionProducts.Where(x =>
                            x.IdProduct == p.IdProduct &&
                            (x.IdShop == 0 ||
                             x.IdShop == shopId) &&
                            (x.IdCurrency == 0 ||
                             x.IdCurrency == currencyDefault.IdCurrency) &&
                            (x.IdCountry == 0 ||
                             x.IdCountry.ToString() == idCountryDefaultConfigration.Value) &&
                            x.IdGroup == 0 ||
                            x.IdCustomer == 0 ||
                            (x.From == dtNoValue || x.From <= now) &&
                            (x.To == dtNoValue || x.To >= now))
                        .ToList();

                var shopPrice = IPriceCalculationForProduct.CalculatePrice(p, candidates);
                var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == p.IdTaxRulesGroup);
                var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == p.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
                var tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
                if (tax != null)
                {
                    shopPrice = shopPrice * (1 + tax.Rate / 100);
                }
                var aggregate = new Blazor.Shop.Model.LogicalEntities.Product
                {
                    EshopProduct = p,
                    eshopProductLangs = eshopProductLangs
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductAttachments = eshopProductAttachments
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopImages = productImages,
                    eshopProductShops = eshopProductShops
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductSuppliers = eshopProductSuppliers
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductTags = eshopProductTags.Where(x => x.IdProduct == id).ToList(),
                    eshopProductSale = eshopProductSale
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductCarrier = eshopProductCarrier
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductCountryTax = eshopProductCountryTax
                    .Where(x => x.IdProduct == (int)id).ToList(), // entity uses int keys
                    eshopProductDownload = eshopProductDownload
                    .Where(x => x.IdProduct == id).ToList(),
                    eshopProductGroupReductionCache = eshopProductGroupReductionCache
                    .Where(x => x.IdProduct == id).ToList(),
                    productTabs = pTabs,
                    ShopPrice = shopPrice
                };
                result.Add(aggregate);
            }
            return result;
        }
        public async Task<Blazor.Shop.Model.LogicalEntities.Product?> GetProductAsync(long id, long shopId, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var prod = _db.EshopProducts.FirstOrDefault(x => x.IdProduct == id);
            if (prod == null) return null;
            var eshopProductLangs = await _db.EshopProductLangs.Where(t=>t.IdProduct == id).ToListAsync(ct);
            var eshopProductAttachments = await _db.EshopProductAttachments.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductShops = await _db.EshopProductShops.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductSuppliers = await _db.EshopProductSuppliers.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductTags = await _db.EshopProductTags.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductSale = await _db.EshopProductSales.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductCarrier = await _db.EshopProductCarriers.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductCountryTax = await _db.EshopProductCountryTaxes.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductDownload = await _db.EshopProductDownloads.Where(t => t.IdProduct == id).ToListAsync(ct);
            var eshopProductGroupReductionCache = await _db.EshopProductGroupReductionCaches.Where(t => t.IdProduct == id).ToListAsync(ct);
          
            var allImages = await _db.EshopImages.Where(t => t.IdProduct == prod.IdProduct).ToListAsync(ct);
            var allImageData = await _db.EshopEshopImageData
                       .Where(x => allImages.Select(i => i.IdImage).Contains(x.IdImage))
                       .ToListAsync(ct);
            var allTabs = await _db.EshopProductsProductTabs.Where(t => t.IdProduct == prod.IdProduct).ToListAsync(ct); ;
            var allTabLangs = await _db.EshopProductTabLangs.Where(x => allTabs.Select(t => t.Id).Contains(x.TabId)).ToListAsync(ct);

            var specialActionProducts = await _db.EshopSpecificPrices.AsNoTracking().Where(t => t.IdProduct == id).ToListAsync(ct);
            var currencyDefault = await _db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == shopId).ConfigureAwait(false);

            var idCountryDefaultConfigration = await _db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == shopId && t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);
            var taxRulesGroups = await _db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync(ct).ConfigureAwait(false);
            var taxRules = await _db.EshopTaxRules.Where(t => taxRulesGroups.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync(ct).ConfigureAwait(false);
            var taxes = await _db.EshopTaxes.Where(t => taxRules.Select(s => (long)s.IdTax).Contains(t.IdTax)).ToListAsync(ct).ConfigureAwait(false);


            var countImages = allImages.Count();
            List<ProductImage> productImages = new List<ProductImage>();
            for (int i = 0; i < countImages; i++)
            {
                ProductImage productImage = new ProductImage() { eshopImage = allImages[i], eshopEshopImage = allImageData[i] };
                productImages.Add(productImage);
            }

            List<ProductTab> pTabs = new List<ProductTab>();
            var productTabs = await _db.EshopProductsProductTabs.Where(t => t.IdProduct == prod.IdProduct).ToListAsync(ct);
            foreach (var tab in productTabs)
            {
                ProductTab pTab = new ProductTab();
                pTab.productTab = tab;
                pTab.productTabLangs = await _db.EshopProductTabLangs.Where(t => t.TabId == tab.Id).ToListAsync(ct);
                pTabs.Add(pTab);
            }

            DateTime now = DateTime.UtcNow;
            DateTime dtNoValue = DateTime.MinValue;
            var candidates = specialActionProducts.Where(x =>
                        x.IdProduct == id &&
                        (x.IdShop == 0 ||
                         x.IdShop == shopId) &&
                        (x.IdCurrency == 0 ||
                         x.IdCurrency == currencyDefault.IdCurrency) &&
                        (x.IdCountry == 0 ||
                         x.IdCountry.ToString() == idCountryDefaultConfigration.Value) &&
                        x.IdGroup == 0 ||
                        x.IdCustomer == 0 ||
                        (x.From == dtNoValue || x.From <= now) &&
                        (x.To == dtNoValue || x.To >= now))
                    .ToList();

            var shopPrice = IPriceCalculationForProduct.CalculatePrice(prod, candidates);
            var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == prod.IdTaxRulesGroup);
            var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == prod.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
            var tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
            if (tax != null)
            {
                shopPrice = shopPrice * (1 + tax.Rate / 100);
            }

            var aggregate = new Blazor.Shop.Model.LogicalEntities.Product
            {
                EshopProduct = prod,
                eshopProductLangs = eshopProductLangs
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductAttachments = eshopProductAttachments
                    .Where(x => x.IdProduct == id).ToList(),
                eshopImages = productImages,
                eshopProductShops = eshopProductShops
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductSuppliers = eshopProductSuppliers
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductTags = eshopProductTags.Where(x => x.IdProduct == id).ToList(),
                eshopProductSale = eshopProductSale
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductCarrier = eshopProductCarrier
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductCountryTax = eshopProductCountryTax
                    .Where(x => x.IdProduct == (int)id).ToList(), // entity uses int keys
                eshopProductDownload = eshopProductDownload
                    .Where(x => x.IdProduct == id).ToList(),
                eshopProductGroupReductionCache = eshopProductGroupReductionCache
                    .Where(x => x.IdProduct == id).ToList(),
                productTabs = pTabs,
                ShopPrice = shopPrice
            };

            return aggregate;
        }

        // ---- create aggregate ----
        public async Task<long> CreateAsync(Blazor.Shop.Model.LogicalEntities.Product aggregate, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var p = aggregate.EshopProduct;
            p.DateAdd = DateTime.UtcNow;
            p.DateUpd = DateTime.UtcNow;
            if (string.IsNullOrEmpty(p.ProductType)) p.ProductType = "standard";

            _db.EshopProducts.Add(p);
            await _db.SaveChangesAsync(ct); // get IdProduct

            // wire children
            foreach (var l in aggregate.eshopProductLangs)
            {
                l.IdProduct = p.IdProduct;
                if (string.IsNullOrWhiteSpace(l.LinkRewrite) && !string.IsNullOrWhiteSpace(l.Name))
                    l.LinkRewrite = l.Name.Trim().ToLower().Replace(' ', '-');
            }
            _db.EshopProductLangs.AddRange(aggregate.eshopProductLangs);

            foreach (var a in aggregate.eshopProductAttachments) { a.IdProduct = p.IdProduct; }
            _db.EshopProductAttachments.AddRange(aggregate.eshopProductAttachments);

            foreach (var s in aggregate.eshopProductShops) { s.IdProduct = p.IdProduct;}
            _db.EshopProductShops.AddRange(aggregate.eshopProductShops);

            foreach (var s in aggregate.eshopProductSuppliers) { s.IdProduct = p.IdProduct;}
            _db.EshopProductSuppliers.AddRange(aggregate.eshopProductSuppliers);

            foreach (var t in aggregate.eshopProductTags) {t.IdProduct = p.IdProduct;}
            _db.EshopProductTags.AddRange(aggregate.eshopProductTags);

            foreach (var d in aggregate.eshopProductDownload){ d.IdProduct = p.IdProduct;}
            _db.EshopProductDownloads.AddRange(aggregate.eshopProductDownload);

            foreach (var g in aggregate.eshopProductGroupReductionCache) {g.IdProduct = p.IdProduct;}
            _db.EshopProductGroupReductionCaches.AddRange(aggregate.eshopProductGroupReductionCache);

            aggregate.productTabs.ForEach(t => t.productTab.IdProduct = p.IdProduct);
            foreach(var g in aggregate.productTabs)
            {
                _db.EshopProductsProductTabs.Add(g.productTab);
                _db.EshopProductTabLangs.AddRange(g.productTabLangs);
            }
            
            aggregate.eshopImages.Select(t=>t.eshopImage).ToList().ForEach(t => t.IdProduct = p.IdProduct);
            _db.EshopImages.AddRange(aggregate.eshopImages.Select(t=>t.eshopImage));
            _db.EshopEshopImageData.AddRange(aggregate.eshopImages.Select(t => t.eshopEshopImage));
            
            // NOTE: carriers, sales, countryTax etc. likewise—set IdProduct, then AddRange

            await _db.SaveChangesAsync(ct);
            return p.IdProduct;
        }

        // ---- update aggregate (simplified) ----
        public async Task<bool> UpdateAsync(Blazor.Shop.Model.LogicalEntities.Product aggregate, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var p = _db.EshopProducts.FirstOrDefault(x => x.IdProduct == aggregate.EshopProduct.IdProduct);

            if (p == null) return false;

            // update core
            aggregate.EshopProduct.DateUpd = DateTime.UtcNow;
            _db.Entry(p).CurrentValues.SetValues(aggregate.EshopProduct);

            // replace language rows (simple approach)
            var id = p.IdProduct;
            await ReplaceCollectionAsync(_db.EshopProductLangs, x => x.IdProduct == id, aggregate.eshopProductLangs, id);
            
            await ReplaceImageCollectionAsync(_db.EshopImages, _db.EshopEshopImageData, aggregate.eshopImages, id);

            // repeat the “replace” pattern for other collections you choose to manage:
            await ReplaceCollectionAsync(_db.EshopProductAttachments, x => x.IdProduct == id, aggregate.eshopProductAttachments, id);
            await ReplaceCollectionAsync(_db.EshopProductShops, x => x.IdProduct == id, aggregate.eshopProductShops, id);
            await ReplaceCollectionAsync(_db.EshopProductSuppliers, x => x.IdProduct == id, aggregate.eshopProductSuppliers, id);
            await ReplaceCollectionAsync(_db.EshopProductTags, x => x.IdProduct == id, aggregate.eshopProductTags, id);
            await ReplaceCollectionAsync(_db.EshopProductCountryTaxes, x => x.IdProduct == id, aggregate.eshopProductCountryTax, id);
            await ReplaceCollectionAsync(_db.EshopProductDownloads, x => x.IdProduct == id, aggregate.eshopProductDownload, id);
            await ReplaceCollectionAsync(_db.EshopProductGroupReductionCaches, x => x.IdProduct == id, aggregate.eshopProductGroupReductionCache, id);
            await ReplaceCollectionAsync(_db.EshopProductCarriers, x => x.IdProduct == id, aggregate.eshopProductCarrier, id);
            await ReplaceCollectionAsync(_db.EshopProductSales, x => x.IdProduct == id, aggregate.eshopProductSale, id);


            foreach(var tab in aggregate.productTabs)
            {
                var dbTab = _db.EshopProductsProductTabs.FirstOrDefault(t => t.Id == tab.productTab.Id);
                if (dbTab != null)
                {
                    dbTab.Name = tab.productTab.Name;
                    dbTab.IdProduct = tab.productTab.IdProduct;
                    dbTab.IdCategory = tab.productTab.IdCategory;

                    foreach (var tabLang in tab.productTabLangs)
                    {
                        var dbTabLang = _db.EshopProductTabLangs.FirstOrDefault(t => t.Id == tabLang.Id);
                        if (dbTabLang != null)
                        {
                            dbTabLang.TabId = tabLang.TabId;
                            dbTabLang.Text = tabLang.Text;
                            dbTabLang.LangId = tabLang.LangId;
                            dbTabLang.Title = tabLang.Title;
                        }
                    }
                }
            }
            _db.SaveChanges();
            return true;
        }

        private async Task ReplaceImageCollectionAsync(DbSet<EshopImage> shopImages, DbSet<EshopEshopImageDatum> images, IEnumerable<ProductImage> imgs, long idProduct)
        {
            var ids = shopImages.Where(t => t.IdProduct == idProduct).Select(t => t.IdImage).ToList();
            await shopImages.Where(t => t.IdProduct == idProduct).ExecuteDeleteAsync();
            imgs.Select(t=>t.eshopImage).ToList().ForEach(t => t.IdProduct = idProduct);
            await shopImages.AddRangeAsync(imgs.Select(t=>t.eshopImage));

            await images.Where(t => ids.Contains(t.IdImage)).ExecuteDeleteAsync();
            await images.AddRangeAsync(imgs.Select(t=>t.eshopEshopImage));
        }

        private async Task ReplaceCollectionAsync<T>(
                                    DbSet<T> set,
                                    Expression<Func<T, bool>> predicate,
                                    IEnumerable<T> incoming,
                                    long idProduct) where T : class
        {
            await set.Where(predicate).ExecuteDeleteAsync();

            var prop = typeof(T).GetProperty("IdProduct");
            foreach (var e in incoming)
            {
                if (prop != null && prop.PropertyType == typeof(long))
                    prop.SetValue(e, idProduct);
            }

            await set.AddRangeAsync(incoming);
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);

            var p = await _db.EshopProducts.FirstOrDefaultAsync(x => x.IdProduct == id, ct);
            if (p == null) return false;

            _db.EshopProductLangs.RemoveRange(_db.EshopProductLangs.Where(x => x.IdProduct == id));
            _db.EshopProductAttachments.RemoveRange(_db.EshopProductAttachments.Where(x => x.IdProduct == id));
            _db.EshopProductShops.RemoveRange(_db.EshopProductShops.Where(x => x.IdProduct == id));
            _db.EshopProductSuppliers.RemoveRange(_db.EshopProductSuppliers.Where(x => x.IdProduct == id));
            _db.EshopProductTags.RemoveRange(_db.EshopProductTags.Where(x => x.IdProduct == id));
            _db.EshopProductDownloads.RemoveRange(_db.EshopProductDownloads.Where(x => x.IdProduct == id));
            _db.EshopProductGroupReductionCaches.RemoveRange(_db.EshopProductGroupReductionCaches.Where(x => x.IdProduct == id));
            _db.EshopProductCarriers.RemoveRange(_db.EshopProductCarriers.Where(x => x.IdProduct == id));
            _db.EshopProductSales.RemoveRange(_db.EshopProductSales.Where(x => x.IdProduct == id));
            _db.EshopProductCountryTaxes.RemoveRange(_db.EshopProductCountryTaxes.Where(x => x.IdProduct == (int)id));
            _db.EshopProducts.Remove(p);
            var ids = _db.EshopImages.Where(t => t.IdProduct == id).Select(t => t.IdImage).ToList();
            _db.EshopImages.RemoveRange(_db.EshopImages.Where(t => t.IdProduct == id));
            _db.EshopEshopImageData.RemoveRange(_db.EshopEshopImageData.Where(t => ids.Contains(t.IdImage)));
            var productTabs = _db.EshopProductsProductTabs.Where(t => t.IdProduct == id);
            _db.EshopProductTabLangs.RemoveRange(_db.EshopProductTabLangs.Where(t => productTabs.Select(s => s.Id).Contains(t.TabId)));
            _db.EshopProductsProductTabs.RemoveRange(productTabs);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<EshopProductLang?> GetLanguageAsync(long productId, long langId, long shopId, CancellationToken ct = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            return   await _db.EshopProductLangs.FirstOrDefaultAsync(x => x.IdProduct == productId && x.IdLang == langId && x.IdShop == shopId, ct);
        }

        public async Task<bool> CreateLanguageAsync(EshopProductLang row, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            // basic guard — ensure the product exists
            bool exists = await _db.EshopProducts.AnyAsync(p => p.IdProduct == row.IdProduct, ct);
                if (!exists) throw new KeyNotFoundException("Product not found.");

                if (string.IsNullOrWhiteSpace(row.LinkRewrite) && !string.IsNullOrWhiteSpace(row.Name))
                    row.LinkRewrite = Slugify(row.Name);

                _db.EshopProductLangs.Add(row);
                await _db.SaveChangesAsync(ct);
                return true;
        }

        public async Task<bool> UpdateLanguageAsync(EshopProductLang row, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var entity = await _db.EshopProductLangs.FirstOrDefaultAsync(
                x => x.IdProduct == row.IdProduct && x.IdLang == row.IdLang && x.IdShop == row.IdShop, ct)
                ?? throw new KeyNotFoundException("Language row not found.");

                // update all editable fields
                entity.Name = row.Name;
                entity.LinkRewrite = string.IsNullOrWhiteSpace(row.LinkRewrite)
                    ? Slugify(row.Name)
                    : row.LinkRewrite.Trim();

                entity.Description = row.Description;
                entity.DescriptionShort = row.DescriptionShort;
                entity.MetaTitle = row.MetaTitle;
                entity.MetaDescription = row.MetaDescription;
                entity.AvailableNow = row.AvailableNow;
                entity.AvailableLater = row.AvailableLater;
                entity.DeliveryInStock = row.DeliveryInStock;
                entity.DeliveryOutStock = row.DeliveryOutStock;

                await _db.SaveChangesAsync(ct);
                return true;
        }

        public async Task<bool> DeleteLanguageAsync(long productId, long langId, long shopId, CancellationToken ct)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(ct);
            var row = await _db.EshopProductLangs.FirstOrDefaultAsync(
                x => x.IdProduct == productId && x.IdLang == langId && x.IdShop == shopId, ct);
                if (row == null) return false;
                _db.EshopProductLangs.Remove(row);
                await _db.SaveChangesAsync(ct);
                return true;
        }

        private static string Slugify(string name)
            => name.Trim().ToLowerInvariant().Replace(' ', '-');
    }
}
