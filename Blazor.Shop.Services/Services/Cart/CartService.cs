using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Cart;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace Blazor.Shop.Services.Services.Cart
{
    public sealed class CartService:ICartService 
    {
        private readonly IDbContextFactory<EshopContext> contextFactory;
        public CartService(IDbContextFactory<EshopContext> ctxtFactory)
        {
            contextFactory = ctxtFactory;
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.Cart> SetProductToCartWithQuantity(string sessionId, long shopId, long productId, long quantity, CancellationToken cancellationToken = default)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            var cart = await GetCartFromSession(sessionId, shopId, cancellationToken).ConfigureAwait(false);
            if(cart == null)
            {
                EshopCart newCart = new EshopCart();
                newCart.SessionId = sessionId;
                newCart.IdShop = shopId;
                newCart.DateAdd = DateTime.Now;
                newCart.DateUpd = DateTime.Now;
                var res = await db.AddAsync<EshopCart>(newCart);
                await db.SaveChangesAsync(cancellationToken);
                cart = await GetCartFromSession(sessionId, shopId, cancellationToken).ConfigureAwait(false);
            }

            var prods = cart.Products.Where(t => t.Item.IdProduct == productId).ToList();
            if (prods == null || !prods.Any())
            {
                EshopCartProduct product = new EshopCartProduct();
                product.DateAdd = DateTime.Now;
                product.Quantity = quantity;
                product.IdShop = shopId;
                product.IdCart = cart.CartInfo.IdCart;
                var prodDb = cart.Products.FirstOrDefault();
                if (prodDb != null)
                {
                    product.IdAddressDelivery = prodDb.Item.IdAddressDelivery;
                    product.IdCustomization = prodDb.Item.IdCustomization;
                    product.IdProductAttribute = prodDb.Item.IdProductAttribute;
                }
                CartItem newProd = new CartItem();
                newProd.Item = product;
                var langs = await db.EshopLangs.ToListAsync();
                var prodLangs = await db.EshopProductLangs.Where(t => t.IdProduct == productId).ToListAsync();
                newProd.ProductNames = new Dictionary<string, string>();
                foreach (var lang in prodLangs)
                {
                    var dbLang = langs.FirstOrDefault(t => t.IdLang == lang.IdLang);
                    if (dbLang != null)
                    {
                        newProd.ProductNames[dbLang.IsoCode.ToLower()] = lang.Name;
                    }
                }

                cart.Products.Add(newProd);
                var res = await db.AddAsync<EshopCartProduct>(product);
            }
            else
            {
                var prodItem = prods.FirstOrDefault()?.Item;
                if(prodItem != null)
                {
                    prodItem.Quantity = quantity;
                    if(prodItem.Quantity == 0)
                    {
                        db.Set<EshopCartProduct>().Remove(prodItem);
                    }
                }
            }
            await db.SaveChangesAsync(cancellationToken);
            return cart;
        }
        public async Task<Blazor.Shop.Model.LogicalEntities.Cart> AddProductToCartWithQuantity(string sessionId, long shopId, long productId, long quantity, CancellationToken cancellationToken = default)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            var cart = await GetCartFromSession(sessionId, shopId, cancellationToken).ConfigureAwait(false);
              if(cart == null)
            {
                EshopCart newCart = new EshopCart();
                newCart.SessionId = sessionId;
                newCart.IdShop = shopId;
                newCart.DateAdd = DateTime.Now;
                newCart.DateUpd = DateTime.Now;
                var res = await db.AddAsync<EshopCart>(newCart);
                await db.SaveChangesAsync(cancellationToken);
                cart = await GetCartFromSession(sessionId, shopId, cancellationToken).ConfigureAwait(false);
            }
            var prods = cart.Products.Where(t => t.Item.IdProduct == productId).ToList();
            if(prods == null || !prods.Any())
            {
                EshopCartProduct product = new EshopCartProduct();
                product.DateAdd = DateTime.UtcNow;
                product.Quantity = quantity;
                product.IdShop = shopId;
                product.IdCart = cart.CartInfo.IdCart;
                product.IdProduct = productId;
                var prodDb = cart.Products.FirstOrDefault();
                if (prodDb != null)
                {
                    product.IdAddressDelivery = prodDb.Item.IdAddressDelivery;
                    product.IdCustomization = prodDb.Item.IdCustomization;
                    product.IdProductAttribute = prodDb.Item.IdProductAttribute;
                }
                CartItem newProd = new CartItem();
                newProd.Item = product;
                var langs = await db.EshopLangs.ToListAsync();
                var prodLangs = await db.EshopProductLangs.Where(t => t.IdProduct == productId).ToListAsync();
                newProd.ProductNames = new Dictionary<string, string>();
                foreach (var lang in prodLangs)
                {
                    var dbLang = langs.FirstOrDefault(t => t.IdLang == lang.IdLang);
                    if (dbLang != null)
                    {
                        newProd.ProductNames[dbLang.IsoCode.ToLower()] = lang.Name;
                    }
                }
                cart.Products.Add(newProd);
                var res = await db.AddAsync<EshopCartProduct>(product);
            }
            else
            {
                var prodItem = prods.FirstOrDefault().Item;
                prodItem.Quantity = prodItem.Quantity + quantity;
            }
            await db.SaveChangesAsync(cancellationToken);
            return cart;
        }
        public async Task<Blazor.Shop.Model.LogicalEntities.Cart> GetCartFromSession(string sessionId, long shopId, CancellationToken cancellationToken = default)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            var eshopCart = await db.Set<EshopCart>().AsNoTracking().FirstOrDefaultAsync(t => t.SessionId == sessionId && t.IdShop == shopId,cancellationToken);

            if (eshopCart == null)
            {
                return null;
            }

            Blazor.Shop.Model.LogicalEntities.Cart result = new Model.LogicalEntities.Cart();
            result.CartInfo = eshopCart;
            var cartRules = db.Set<EshopCartCartRule>().AsNoTracking().Where(t=>t.IdCart == eshopCart.IdCart).ToList();
            var idsCartRules = cartRules.Select(s => s.IdCartRule);
            var rules = db.Set<EshopCartRule>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToList();
            var langRules = db.Set<EshopCartRuleLang>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToList();
            var productRules = db.Set<EshopCartRuleProductRuleGroup>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToList();
            var shops = db.Set<EshopCartRuleShop>().AsNoTracking().Where(t=> idsCartRules.Contains(t.IdCartRule)).ToList();
            var combinations = db.Set<EshopCartRuleCombination>().AsNoTracking().Where(t=> idsCartRules.Contains(t.IdCartRule1) || idsCartRules.Contains(t.IdCartRule2)).ToList();
            var cartProducts = db.Set<EshopCartProduct>().AsNoTracking().Where(t => t.IdCart == eshopCart.IdCart).ToList();
            var productNames = db.Set<EshopProductLang>().AsNoTracking().Where(t => cartProducts.Select(s => s.IdProduct).Contains(t.IdProduct)).ToList();
            var langs = await db.EshopLangs.ToListAsync();
           
            result.CartRules = new List<CartRule>();

            foreach(var rule in rules)
            {
                CartRule cRule = new CartRule();
                cRule.Rule = rule;
                cRule.Langs = langRules.Where(t=>t.IdCartRule == rule.IdCartRule).ToList();
                cRule.ProductRuleGroups = productRules.Where(t => t.IdCartRule == rule.IdCartRule).ToList();
                cRule.Shops = shops.Where(t => t.IdCartRule == rule.IdCartRule).ToList();
                cRule.Combinations = combinations.Where(t => t.IdCartRule1 == rule.IdCartRule || t.IdCartRule2 == rule.IdCartRule).ToList();
                result.CartRules.Add(cRule);
            }

            result.Products = new List<CartItem>();
            foreach(var prod in cartProducts)
            {
                CartItem cProd = new CartItem();
                cProd.Item = prod;
                cProd.ProductNames = new Dictionary<string, string>();
                var langNames = productNames.Where(t=>t.IdProduct == prod.IdProduct).ToList();
                foreach(var langName in langNames)
                {
                    var language = langs.FirstOrDefault(r => r.IdLang == langName.IdLang);
                    if(language != null)
                    {
                        cProd.ProductNames[language.IsoCode.ToLower()] = langName.Name;
                    }
                }    
                result.Products.Add(cProd);
            }
            return result;
        }

        // The caller supplies an ID that fits the mapped cart key column.
        public async Task<string> InsertAsync(Blazor.Shop.Model.LogicalEntities.Cart cart, CancellationToken cancellationToken = default)
        {
            var cartId = GetCartId(cart);
            var products = GetProducts(cart);
            var ruleIds = GetRuleIds(cart);

            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

            return await InTransactionAsync(db, async ct =>
            {
                var now = DateTime.UtcNow;
                var row = new EshopCart();
                db.Entry(row).CurrentValues.SetValues(cart.CartInfo);
                row.DateAdd = now;
                row.DateUpd = now;
                row.DeliveryOption = string.Empty;
                db.Add(row);

                foreach (var product in products.Values)
                    db.Add(CreateProduct(cartId, product, now));

                await SyncRulesAsync(db, cartId, ruleIds, [], ct);
                await db.SaveChangesAsync(ct);
                return cartId;
            }, cancellationToken);
        }

        // Products and CartRules are complete lists. An empty list clears that collection.
        public async Task<bool> UpdateAsync(Blazor.Shop.Model.LogicalEntities.Cart cart, CancellationToken cancellationToken = default)
        {
            var cartId = GetCartId(cart);
            var products = GetProducts(cart);
            var ruleIds = GetRuleIds(cart);

            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

            return await InTransactionAsync(db, async ct =>
            {
                var row = await db.Set<EshopCart>().AsTracking()
                    .SingleOrDefaultAsync(x => x.IdCart == cartId, ct);
                if (row is null)
                    return false;

                var now = DateTime.UtcNow;
                var entry = db.Entry(row);
                var input = db.Entry(cart.CartInfo).CurrentValues;
                foreach (var property in entry.CurrentValues.Properties)
                {
                    if (property.Name is not (nameof(EshopCart.IdCart)
                        or nameof(EshopCart.DateAdd) or nameof(EshopCart.DateUpd)))
                    {
                        entry.CurrentValues[property] = input[property];
                    }
                }
                row.DateUpd = now;
                // Touch the parent even when only the collections changed.
                entry.Property(x => x.DateUpd).IsModified = true;

                var currentProducts = await db.Set<EshopCartProduct>().AsTracking()
                    .Where(x => x.IdCart == cartId)
                    .ToDictionaryAsync(ProductKey, ct);

                foreach (var (key, current) in currentProducts)
                {
                    if (products.TryGetValue(key, out var desired))
                    {
                        current.Quantity = desired.Quantity;
                        current.IdShop = desired.IdShop;
                    }
                    else
                    {
                        db.Remove(current);
                    }
                }

                foreach (var (key, desired) in products)
                {
                    if (!currentProducts.ContainsKey(key))
                        db.Add(CreateProduct(row.IdCart, desired, now));
                }

                var currentRules = await db.Set<EshopCartCartRule>().AsTracking()
                    .Where(x => x.IdCart == cartId)
                    .ToListAsync(ct);

                await SyncRulesAsync(db, row.IdCart, ruleIds, currentRules, ct);
                await db.SaveChangesAsync(ct);
                return true;
            }, cancellationToken);
        }

        public async Task<bool> DeleteAsync(string cartId, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(cartId);

            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

            return await InTransactionAsync(db, async ct =>
            {
                var row = await db.Set<EshopCart>().AsTracking()
                    .SingleOrDefaultAsync(x => x.IdCart == cartId, ct);
                if (row is null)
                    return false;

                var products = await db.Set<EshopCartProduct>().AsTracking()
                    .Where(x => x.IdCart == cartId)
                    .ToListAsync(ct);
                var ruleLinks = await db.Set<EshopCartCartRule>().AsTracking()
                    .Where(x => x.IdCart == cartId)
                    .ToListAsync(ct);

                db.RemoveRange(products);
                db.RemoveRange(ruleLinks);
                db.Remove(row);
                await db.SaveChangesAsync(ct);
                return true;
            }, cancellationToken);
        }

        private static Task<TResult> InTransactionAsync<TResult>(
            EshopContext db,
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken cancellationToken)
        {
            var strategy = db.Database.CreateExecutionStrategy();

            return strategy.ExecuteAsync(operation, async (write, ct) =>
            {
                // A retry reloads the cart and rebuilds the changes from the input.
                db.ChangeTracker.Clear();
                await using var transaction =
                    await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

                var result = await write(ct);
                await transaction.CommitAsync(ct);
                return result;
            }, cancellationToken);
        }

        private static async Task SyncRulesAsync(
            EshopContext db,
            string cartId,
            HashSet<long> desiredIds,
            IReadOnlyCollection<EshopCartCartRule> currentLinks,
            CancellationToken cancellationToken)
        {
            var currentIds = currentLinks.Select(x => x.IdCartRule).ToHashSet();

            foreach (var batch in desiredIds.Except(currentIds).Chunk(500))
            {
                var existingIds = await db.Set<EshopCartRule>()
                    .Where(x => batch.Contains(x.IdCartRule))
                    .Select(x => x.IdCartRule)
                    .ToListAsync(cancellationToken);

                if (existingIds.Count != batch.Length)
                {
                    var missingIds = string.Join(", ", batch.Except(existingIds));
                    throw new KeyNotFoundException($"Cart rules do not exist: {missingIds}.");
                }

                foreach (var id in existingIds)
                    db.Add(new EshopCartCartRule { IdCart = cartId, IdCartRule = id });
            }

            db.RemoveRange(currentLinks.Where(x => !desiredIds.Contains(x.IdCartRule)));
        }

        private static string GetCartId(Blazor.Shop.Model.LogicalEntities.Cart cart)
        {
            ArgumentNullException.ThrowIfNull(cart);
            ArgumentNullException.ThrowIfNull(cart.CartInfo);
            ArgumentException.ThrowIfNullOrWhiteSpace(cart.CartInfo.IdCart);
            return cart.CartInfo.IdCart;
        }

        private static Dictionary<(long Product, long Attribute, long Customization, long Address),EshopCartProduct> GetProducts(Blazor.Shop.Model.LogicalEntities.Cart cart)
        {
            ArgumentNullException.ThrowIfNull(cart.Products);
            var products = new Dictionary<(long, long, long, long), EshopCartProduct>();

            foreach (var cartItem in cart.Products)
            {
                var product = cartItem?.Item
                    ?? throw new ArgumentException("Each cart line must contain an item.", nameof(cart));

                if (product.Quantity <= 0)
                    throw new ArgumentException("Cart line quantities must be positive.", nameof(cart));

                if (!products.TryAdd(ProductKey(product), product))
                    throw new ArgumentException("The cart contains duplicate product lines.", nameof(cart));
            }

            return products;
        }

        private static HashSet<long> GetRuleIds(Blazor.Shop.Model.LogicalEntities.Cart cart)
        {
            ArgumentNullException.ThrowIfNull(cart.CartRules);
            var ids = new HashSet<long>();

            foreach (var cartRule in cart.CartRules)
            {
                var id = cartRule?.Rule?.IdCartRule ?? 0;
                if (id <= 0)
                    throw new ArgumentException("Each cart rule must have an existing ID.", nameof(cart));

                ids.Add(id);
            }

            return ids;
        }

        private static (long Product, long Attribute, long Customization, long Address)
            ProductKey(EshopCartProduct row) =>
            (row.IdProduct, row.IdProductAttribute, row.IdCustomization, row.IdAddressDelivery);

        private static EshopCartProduct CreateProduct(
            string cartId, EshopCartProduct source, DateTime now) => new()
            {
                IdCart = cartId,
                IdProduct = source.IdProduct,
                IdProductAttribute = source.IdProductAttribute,
                IdCustomization = source.IdCustomization,
                IdAddressDelivery = source.IdAddressDelivery,
                IdShop = source.IdShop,
                Quantity = source.Quantity,
                DateAdd = now
            };
    }

}
