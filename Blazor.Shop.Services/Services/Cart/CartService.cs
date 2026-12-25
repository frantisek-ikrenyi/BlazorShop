using Blazor.Shop.Model;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Cart;
using Blazor.Shop.Services.Interfaces.PriceCalculation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace Blazor.Shop.Services.Services.Cart
{
    public enum DiscountRange
    {
        Unknown,
        Order,
        SingleProduct,
        CheapestProduct,
        ProductRange
    }

    public sealed class CartService:ICartService 
    {
        private readonly IDbContextFactory<EshopContext> contextFactory;
        public CartService(IDbContextFactory<EshopContext> ctxtFactory)
        {
            contextFactory = ctxtFactory;
        }

        private bool CheckRuleForAlreadyDiscounted(EshopCartRule? rule, CartItem prod)
        {
            if(rule.ReductionExcludeSpecial == 1)
            {
                return prod.ProductUnitPrice == prod.UnitPrice;
            }
            return true;
        }

        private bool CheckRuleForAlreadyDiscounted(EshopCartRule? rule, RelatedProduct prod)
        {
            if (rule.ReductionExcludeSpecial == 1)
            {
                return prod.ProductUnitPrice == prod.UnitPrice;
            }
            return true;
        }

        private bool CheckDiscountIsEligibleForCart(Blazor.Shop.Model.LogicalEntities.Cart cart, decimal totalPriceWithVat, decimal totalPriceWithoutVat, EshopCartRule? rule, decimal shippingWithVat, decimal shipping)
        {
            if (rule.MinimumAmount > 0 && rule.MinimumAmountShipping == 1 && rule.MinimumAmountTax == 1)
            {
                return (totalPriceWithVat + shipping) > rule.MinimumAmount;
            }
            if (rule.MinimumAmount > 0 && rule.MinimumAmountShipping == 0 && rule.MinimumAmountTax == 1)
            {
                return totalPriceWithVat > rule.MinimumAmount;
            }
            if (rule.MinimumAmount > 0 && rule.MinimumAmountShipping == 0 && rule.MinimumAmountTax == 0)
            {
                return totalPriceWithoutVat > rule.MinimumAmount;
            }
            if (rule.MinimumAmount > 0 && rule.MinimumAmountShipping == 1 && rule.MinimumAmountTax == 0)
            {
                return (totalPriceWithoutVat + shipping) > rule.MinimumAmount;
            }
            return true;
        }

        private Tuple<decimal,decimal> GetTotalPriceForCartItemWithAndWithoutTax(Blazor.Shop.Model.LogicalEntities.Cart cart, decimal totalPriceWithVat, decimal totalPriceWithoutVat,  CartItem prod, EshopCartRule? rule, CartItem cheapest, CartItem mostExpensive, Tuple<Dictionary<long, List<long>?>, long> rangeProductData)
        {
            decimal totalWithVat = 0;
            decimal totalWithoutVat = 0;
            decimal discountAmountPercentage = 0;
            decimal discountAmountProduct = 0;

            DiscountRange range = DiscountRange.Unknown;
            
            if(rule.ReductionProduct == 0)
            {
                range = DiscountRange.Order;
            }

            if(rule.ReductionProduct > 0)
            {
                range = DiscountRange.SingleProduct;
            }

            if(rule.ReductionProduct == -1)
            {
                range = DiscountRange.CheapestProduct;
            }

            if(rule.ReductionProduct == -2)
            {
                range = DiscountRange.ProductRange;
            }

            Func<CartItem, bool> ApplyDiscountOnProduct = item => false;
            Func<CartItemService, bool> ApplyDiscountOnServiceItem = item => false;
            Func<Model.RelatedProduct, bool> ApplyDiscountOnAccessory = item => false;

            if (rule != null && rule.ReductionPercent > 0 && range == DiscountRange.Order)
            {
                discountAmountPercentage = rule.ReductionPercent;
                ApplyDiscountOnProduct = item => CheckRuleForAlreadyDiscounted(rule,item);
                ApplyDiscountOnServiceItem = item => true;
                ApplyDiscountOnAccessory = item => CheckRuleForAlreadyDiscounted(rule, item);
            }

            if (rule != null && rule.ReductionPercent > 0 && range == DiscountRange.SingleProduct)
            {
                discountAmountPercentage = rule.ReductionPercent;
                ApplyDiscountOnProduct = item => item.Item.IdProduct == rule.ReductionProduct && CheckRuleForAlreadyDiscounted(rule, item);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionPercent > 0 && range == DiscountRange.CheapestProduct)
            {
                discountAmountPercentage = rule.ReductionPercent;

                ApplyDiscountOnProduct = item => item.Item.IdProduct == cheapest.Item.IdProduct && CheckRuleForAlreadyDiscounted(rule, cheapest);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionPercent > 0 && range == DiscountRange.ProductRange)
            {
                discountAmountPercentage = rule.ReductionPercent;

                ApplyDiscountOnProduct = item => rangeProductData.Item1.Keys.Contains(item.Item.IdProduct) && (rangeProductData.Item1[item.Item.IdProduct] == null || rangeProductData.Item1[item.Item.IdProduct].Contains(item.Item.IdProductAttribute)) && CheckRuleForAlreadyDiscounted(rule, item);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionAmount > 0 && range == DiscountRange.Order)
            {
                discountAmountProduct = rule.ReductionAmount/prod.Item.Quantity;
                ApplyDiscountOnProduct = item => item.UnitPrice > discountAmountProduct && CheckRuleForAlreadyDiscounted(rule, item) && item.Item.IdProductAttribute == mostExpensive.Item.IdProductAttribute && item.Item.IdProduct == mostExpensive.Item.IdProduct; 
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionAmount > 0 && range == DiscountRange.SingleProduct)
            {
                discountAmountProduct = rule.ReductionAmount / prod.Item.Quantity;
                ApplyDiscountOnProduct = item => item.UnitPrice > discountAmountProduct && item.Item.IdProduct == rule.ReductionProduct && CheckRuleForAlreadyDiscounted(rule, item);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionAmount > 0 && range == DiscountRange.CheapestProduct)
            {
                discountAmountProduct = rule.ReductionAmount / prod.Item.Quantity;

                ApplyDiscountOnProduct = item => item.UnitPrice > discountAmountProduct && item.Item.IdProduct == cheapest.Item.IdProduct && CheckRuleForAlreadyDiscounted(rule, cheapest);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (rule != null && rule.ReductionAmount > 0 && range == DiscountRange.ProductRange)
            {
                long countItems = 0;
                foreach(var p in cart.Products)
                {
                    if(rangeProductData.Item1.Keys.Contains(p.Item.IdProduct) && (rangeProductData.Item1[p.Item.IdProduct] == null || rangeProductData.Item1[p.Item.IdProduct].Contains(p.Item.IdProductAttribute)) && CheckRuleForAlreadyDiscounted(rule, p))
                    {
                        countItems += p.Item.Quantity;
                    }
                }
                if (countItems > 0 && rangeProductData.Item1.Keys.Contains(prod.Item.IdProduct) && (rangeProductData.Item1[prod.Item.IdProduct] == null || rangeProductData.Item1[prod.Item.IdProduct].Contains(prod.Item.IdProductAttribute)) && CheckRuleForAlreadyDiscounted(rule, prod))
                {
                    var productPriceShare = prod.UnitPrice * (decimal) (prod.Item.Quantity/countItems);
                    var ruleReductionShare = rule.ReductionAmount*(decimal) (prod.Item.Quantity / countItems);
                    discountAmountProduct = ruleReductionShare;
                    if (productPriceShare < ruleReductionShare)
                    {
                        discountAmountProduct = productPriceShare;
                    }
                }
                ApplyDiscountOnProduct = item => rangeProductData.Item1.Keys.Contains(item.Item.IdProduct) && (rangeProductData.Item1[item.Item.IdProduct] == null || rangeProductData.Item1[item.Item.IdProduct].Contains(item.Item.IdProductAttribute)) && CheckRuleForAlreadyDiscounted(rule, item);
                ApplyDiscountOnServiceItem = item => false;
                ApplyDiscountOnAccessory = item => false;
            }

            if (ApplyDiscountOnProduct.Invoke(prod))
            {
                if (discountAmountPercentage > 0)
                {
                    prod.UnitPrice = prod.UnitPrice * (1 - (decimal)(discountAmountPercentage / 100));
                }
                if (discountAmountProduct > 0)
                {
                    prod.UnitPrice = prod.UnitPrice - discountAmountProduct;
                }
            }

            totalWithVat += prod.UnitPrice * prod.Item.Quantity * (1 + prod.Tax.Rate/100);
            totalWithoutVat += prod.UnitPrice * prod.Item.Quantity;
            
            foreach (var svc in prod.SelectedServices.Services)
            {
                if(ApplyDiscountOnServiceItem.Invoke(svc))
                {
                    if (discountAmountPercentage > 0)
                    {
                        svc.Info.UnitPriceTaxExcl = svc.Info.UnitPriceTaxExcl * (1 - (decimal)(discountAmountPercentage / 100));
                        svc.Info.UnitPriceTaxIncl = svc.Info.UnitPriceTaxIncl * (1 - (decimal)(discountAmountPercentage / 100));
                    }
                }
                totalWithVat +=  svc.TotalPriceTaxIncl;
                totalWithoutVat += svc.TotalPriceTaxExcl;
            }
            foreach (var accessory in prod.RelatedProducts)
            {
                if (accessory.Checked)
                {
                    if (ApplyDiscountOnAccessory.Invoke(accessory))
                    {
                        if (discountAmountPercentage > 0)
                        {
                            accessory.UnitPrice = accessory.UnitPrice * (1 - (decimal)(discountAmountPercentage / 100));
                        }
                    }
                    totalWithVat += accessory.UnitPrice * prod.Item.Quantity * (1 + accessory.Tax.Rate);
                    totalWithoutVat += accessory.UnitPrice * prod.Item.Quantity;
                }
            }
            return new Tuple<decimal, decimal>(totalWithoutVat, totalWithVat);
        }

        private Tuple<decimal, decimal> GetPricesWithAndWithoutTax(Blazor.Shop.Model.LogicalEntities.Cart cart)
        {
            decimal totalWithVat = 0;
            decimal totalWithoutVat = 0;

            foreach (var prod in cart.Products)
            {
                totalWithVat += prod.UnitPrice * prod.Item.Quantity * (1 + prod.Tax.Rate/100);
                totalWithoutVat += prod.UnitPrice * prod.Item.Quantity;
                foreach (var svc in prod.SelectedServices.Services)
                {
                    totalWithVat += svc.TotalPriceTaxIncl;
                    totalWithoutVat += svc.TotalPriceTaxExcl;
                }
                foreach (var accessory in prod.RelatedProducts)
                {
                    if (accessory.Checked)
                    {
                        totalWithVat += accessory.UnitPrice * prod.Item.Quantity * (1 + accessory.Tax.Rate/100);
                        totalWithoutVat += accessory.UnitPrice * prod.Item.Quantity;
                    }
                }
            }
            return new Tuple<decimal, decimal>(totalWithVat, totalWithoutVat);
        }

        private async Task<Tuple<decimal,decimal>> EstimateShippingCostFortCart(Blazor.Shop.Model.LogicalEntities.Cart cart, decimal totalPrice)
        {
            await using var db = await contextFactory.CreateDbContextAsync(default);
            var idCountryDefaultConfigration = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == cart.CartInfo.IdShop && t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);
            var idCarrier = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == cart.CartInfo.IdShop && t.Name == "PS_CARRIER_DEFAULT").ConfigureAwait(false);
            var freePrice = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == cart.CartInfo.IdShop && t.Name == "PS_SHIPPING_FREE_PRICE").ConfigureAwait(false);
            var freeWeight = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == cart.CartInfo.IdShop && t.Name == "PS_SHIPPING_FREE_WEIGHT").ConfigureAwait(false);
            var allProducts = cart.Products.Select(t => t.Item.IdProduct).Distinct().ToList();
            var allInfo = await db.EshopProducts.Where(t => allProducts.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var currencyDefault = await db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == cart.CartInfo.IdShop).ConfigureAwait(false);
            var defaultCountry = await db.EshopCountries.FirstOrDefaultAsync(t => t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
            decimal totalWeight = 0;
            foreach (var prod in cart.Products)
            {
                var prodInfo = allInfo.FirstOrDefault(t => t.IdProduct == prod.Item.IdProduct);
                totalWeight += prod.Item.Quantity * prodInfo.Weight;

                foreach (var accessory in prod.RelatedProducts)
                {
                    if (accessory.Checked)
                    {
                        totalWeight += accessory.Product.Weight * prod.Item.Quantity;
                    }
                }
            }

            var rangeW = await db.EshopRangeWeights.FirstOrDefaultAsync(t => t.IdCarrier.ToString() == idCarrier.Value && t.Delimiter1 <= totalWeight && t.Delimiter2 >= totalWeight);
            var rangeP = await db.EshopRangePrices.FirstOrDefaultAsync(t => t.IdCarrier.ToString() == idCarrier.Value && t.Delimiter1 <= totalPrice && t.Delimiter2 >= totalPrice);
            long idRangeW = 0;
            if(rangeW != null)
            {
                idRangeW = rangeW.IdRangeWeight;
            }

            long idRangeP = 0;
            if (rangeP != null)
            {
                idRangeP = rangeP.IdRangePrice;
            }
            var delivery = await db.EshopDeliveries.FirstOrDefaultAsync(t => t.IdZone == defaultCountry.IdZone && t.IdShop == cart.CartInfo.IdShop && t.IdCarrier.ToString() == idCarrier.Value &&
            (t.IdRangeWeight == idRangeW || t.IdRangePrice == idRangeP));
            if(delivery.Price > 0)
            {
                var taxRuleGroupShops = await db.EshopCarrierTaxRulesGroupShops.FirstOrDefaultAsync(t => t.IdCarrier.ToString() == idCarrier.Value && t.IdShop == cart.CartInfo.IdShop).ConfigureAwait(false);
                var group = await db.EshopTaxRulesGroups.FirstOrDefaultAsync(t => t.IdTaxRulesGroup == taxRuleGroupShops.IdTaxRulesGroup).ConfigureAwait(false);
                var taxRule = await db.EshopTaxRules.FirstOrDefaultAsync(t => t.IdTaxRulesGroup == group.IdTaxRulesGroup).ConfigureAwait(false);
                var tax = await db.EshopTaxes.FirstOrDefaultAsync(t => t.IdTax == taxRule.IdTax).ConfigureAwait(false);
                decimal taxShipping = 0;
                if(tax != null)
                {
                    taxShipping = delivery.Price * tax.Rate;
                }
                return new Tuple<decimal, decimal>(delivery.Price, delivery.Price + taxShipping);
            }

            return new Tuple<decimal, decimal>(0, 0);
        }

        private bool CheckDiscountForRange(EshopCartRule rule, Blazor.Shop.Model.LogicalEntities.Cart cart, long Quantity, Dictionary<long, List<long>?> prodsWithAttributes)
        {
            if (rule.ReductionProduct != -2)
            {
                return true;
            }
            long numberOfProduct = 0;
            foreach (var item in cart.Products)
            {
                if (prodsWithAttributes.Keys.Contains(item.Item.IdProduct))
                {
                    if (prodsWithAttributes[item.Item.IdProduct] == null)
                    {
                        numberOfProduct += item.Item.Quantity;
                    }
                    else if (prodsWithAttributes[item.Item.IdProduct].Contains(item.Item.IdProductAttribute))
                    {
                        numberOfProduct += item.Item.Quantity;
                    }
                }
            }
            return numberOfProduct >= Quantity;
        }

        private async Task<Tuple<Dictionary<long,List<long>>,long>?> GetProductRangeForRule(EshopCartRule rule)
        {
            await using var db = await contextFactory.CreateDbContextAsync(default);
            var group = await db.EshopCartRuleProductRuleGroups.FirstOrDefaultAsync(t => t.IdCartRule == rule.IdCartRule);
            var productGroup = await db.EshopCartRuleProductRules.FirstOrDefaultAsync(t => t.IdProductRuleGroup == group.IdProductRuleGroup);

            Dictionary<long, List<long>?> result = new Dictionary<long, List<long>?>();
            if (productGroup.Type == "products")
            {
                var prods = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var prodsEligible = prods.Select(t => t.IdItem).ToList();
                foreach(var prd in prodsEligible)
                {
                    result[prd] = null;
                }    
            }
            if(productGroup.Type == "categories")
            {
                var cats = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var categoriesIds = cats.Select(t => t.IdItem).ToList();
                var catProds = await db.EshopCategoryProducts.Where(t => categoriesIds.Contains(t.IdCategory)).ToListAsync().ConfigureAwait(false);
                var prodsEligible = catProds.Select(r=>r.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = null;
                }
            }
            if(productGroup.Type == "attributes")
            {
                var attributes = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var attIds = attributes.Select(t => t.IdItem).ToList();
                var prodsCombinations = await db.EshopProductAttributeCombinations.Where(t => attIds.Contains(t.IdAttribute)).ToListAsync().ConfigureAwait(false);
                var prodAttIds = prodsCombinations.Select(t => t.IdProductAttribute).Distinct().ToList();
                var prods = await db.EshopProductAttributes.Where(t => prodAttIds.Contains(t.IdProductAttribute)).ToListAsync();
                var prodsEligible = prods.Select(t => t.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = prods.Where(t=>t.IdProduct == prd).Select(t=>t.IdProductAttribute).Distinct().ToList();
                }
            }
            if (productGroup.Type == "manufacturers")
            {
                var mans = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var manIds = mans.Select(t => t.IdItem).ToList();
                var prods = await db.EshopProducts.Where(t=>t.IdManufacturer != null && manIds.Contains(t.IdManufacturer.Value)).ToListAsync().ConfigureAwait(false);
                var prodsEligible = prods.Select(t => t.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = null;
                }
            }
            if (productGroup.Type == "suppliers")
            {
                var sups = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var supIds = sups.Select(t => t.IdItem).ToList();
                var prods = await db.EshopProductSuppliers.Where(t=>supIds.Contains(t.IdSupplier)).ToListAsync().ConfigureAwait(false);
                var prodsEligible = prods.Select(t => t.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = null;
                }
            }
            if (productGroup.Type == "combinations")
            {
                var attributes = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var attIds = attributes.Select(t => t.IdItem).ToList();
                var prods = await db.EshopProductAttributes.Where(t => attIds.Contains(t.IdProductAttribute)).ToListAsync();
                var prodsEligible = prods.Select(t => t.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = prods.Where(t => t.IdProduct == prd).Select(t => t.IdProductAttribute).Distinct().ToList();
                }
            }
            if (productGroup.Type == "features")
            {
                var features = await db.EshopCartRuleProductRuleValues.Where(t => t.IdProductRule == productGroup.IdProductRule).ToListAsync().ConfigureAwait(false);
                var featIds = features.Select(t => t.IdItem).ToList();
                var prods = await db.EshopFeatureProducts.Where(t=>featIds.Contains(t.IdFeature)).ToListAsync().ConfigureAwait(false);
                var prodsEligible = prods.Select(t => t.IdProduct).Distinct().ToList();
                foreach (var prd in prodsEligible)
                {
                    result[prd] = null;
                }
            }
            return new Tuple<Dictionary<long, List<long>?>, long>(result, group.Quantity);
        }
        public async Task<Tuple<bool, decimal, decimal, decimal>> ApplyDiscountForCart(Blazor.Shop.Model.LogicalEntities.Cart cart, String code)
        {
            var prices = GetPricesWithAndWithoutTax(cart);
            var discountCodes = await GetDiscountCodesAsync(cart.CartInfo.IdShop).ConfigureAwait(false);
            var discountCode = discountCodes.FirstOrDefault(t => t.Code.ToLower() == code.ToLower());
            if (discountCode == null)
            {   
                return new Tuple<bool, decimal, decimal, decimal>(false, prices.Item1, prices.Item2, 0);
            }
            var shipping = await EstimateShippingCostFortCart(cart, prices.Item2);
            var discountOk = CheckDiscountIsEligibleForCart(cart, prices.Item1, prices.Item2, discountCode, shipping.Item2, shipping.Item1);
            if(!discountOk)
            {
                return new Tuple<bool, decimal, decimal, decimal>(false, prices.Item1, prices.Item2, 0);
            }
            decimal total = 0;
            decimal totalVat = 0;

            var cheapest = cart.Products.OrderBy(t => t.UnitPrice).FirstOrDefault();
            var mostExpensive = cart.Products.OrderByDescending(t => t.UnitPrice).FirstOrDefault();
            Tuple<Dictionary<long, List<long>?>, long> rangeProductData = new Tuple<Dictionary<long, List<long>?>, long>(new Dictionary<long, List<long>?>(),0);
            
            if (discountCode.ReductionProduct == -2)
            {
                rangeProductData = await GetProductRangeForRule(discountCode);
                bool discountRangeOk = CheckDiscountForRange(discountCode, cart, rangeProductData.Item2, rangeProductData.Item1);
                if (!discountRangeOk)
                {
                    return new Tuple<bool, decimal, decimal, decimal>(false, prices.Item1, prices.Item2, 0);
                }
            }
            foreach (var product in cart.Products)
            {
                List<long> idsProdsRange = new List<long>();
               
                var prodPrices = GetTotalPriceForCartItemWithAndWithoutTax(cart, prices.Item1, prices.Item2, product, discountCode, cheapest, mostExpensive,rangeProductData);
                total += prodPrices.Item1;
                totalVat += prodPrices.Item2; 
            }
            return new Tuple<bool, decimal, decimal, decimal>(true, totalVat, total, totalVat - prices.Item1);
        }

        public async Task<List<EshopCartRule>> GetDiscountCodesAsync(long shopId, CancellationToken cancellationToken = default)
        {
            await using var db =
                await contextFactory.CreateDbContextAsync(cancellationToken);

            var now = DateTime.UtcNow;

            return await db.Set<EshopCartRule>()
                .AsNoTracking()
                .Where(x =>
                    x.Active == 1 &&
                    x.Quantity > 0 &&
                    x.DateFrom <= now &&
                    x.DateTo >= now &&
                    x.Code != null &&
                    x.Code.Trim() != "" &&
                    (
                        db.Set<EshopCartRuleShop>().Any(s =>
                            s.IdCartRule == x.IdCartRule &&
                            s.IdShop == shopId)
                    ))
                .OrderBy(x => x.Priority)
                .ThenBy(x => x.Code)
                .ToListAsync(cancellationToken);
        }

        private async Task<Tuple<decimal, decimal>> GetPricesForServiceForProduct(EshopProductService? service, EshopProductServiceShop? shopData, List<EshopProductServicePriceRange> ranges, EshopProduct? product, EshopTax? tax, long defaultCurrency)
        {
            decimal priceWithoutTax = 0;
            decimal priceTax = 0;
            if(service != null)
            { 
                if(service.PricingType == ServicePricingType.PercentageOfProductPrice && product != null && service.Percentage != null)
                {
                    priceWithoutTax = service.Percentage.Value * product.UnitPrice;
                    if(shopData.MaximumProductPrice!= null && product.Price > shopData.MaximumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if (shopData.MinimumProductPrice != null && product.Price < shopData.MinimumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if(priceWithoutTax > 0 && tax != null)
                    {
                        priceTax=tax.Rate * priceWithoutTax + priceWithoutTax;
                    }
                }
                if(service.PricingType == ServicePricingType.PriceRange && product != null && product.UnitPrice > 0)
                {
                    var range = ranges.FirstOrDefault(t => t.PriceFrom <= product.Price && t.PriceTo >= product.Price && t.IdShop == shopData?.IdShop && t.IdCurrency == defaultCurrency);
                    if (range != null)
                    {
                        priceWithoutTax = range.ServicePrice;
                    }
                    if (shopData.MaximumProductPrice != null && product.Price > shopData.MaximumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if (shopData.MinimumProductPrice != null && product.Price < shopData.MinimumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if (priceWithoutTax > 0 && tax != null)
                    {
                        priceTax = tax.Rate * priceWithoutTax + priceWithoutTax;
                    }
                }
                if(service.PricingType == ServicePricingType.FixedPrice)
                {
                    if (shopData?.Price != null)
                    {
                        priceWithoutTax = shopData.Price.Value;
                    }
                    if (shopData.MaximumProductPrice != null && product.Price > shopData.MaximumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if (shopData.MinimumProductPrice != null && product.Price < shopData.MinimumProductPrice.Value)
                    {
                        priceWithoutTax = -1;
                    }
                    if (priceWithoutTax > 0 && tax != null)
                    {
                        priceTax = tax.Rate * priceWithoutTax + priceWithoutTax;
                    }
                }
                if(service.PricingType == ServicePricingType.CustomCalculation)
                {
                    priceTax = 0;
                    priceWithoutTax = 0;
                }
            }
            return new Tuple<decimal, decimal>(priceWithoutTax, priceTax);
        }

        private async Task<string> GetImageUrl(EshopContext? db, long productId)
        {
            var image = await db.EshopImages.OrderByDescending(s => s.Cover).FirstOrDefaultAsync(t => t.IdProduct == productId);

            string data = "";
            if (image != null)
            {
                var imageData = await db.EshopEshopImageData.FirstOrDefaultAsync(t => t.IdImage == image.IdImage);
                data = imageData != null ? imageData.Data : string.Empty;
            }

            if (image != null && data != null)
            {
                return $"data:image/jpeg;base64,{data}";
            }
            return String.Empty;
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.Cart> SetProductToCartWithQuantity(string sessionId, long shopId, long productId, long attributeId, long quantity, CancellationToken cancellationToken = default)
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

            var prods = cart.Products.Where(t => t.Item.IdProduct == productId && t.Item.IdProductAttribute == attributeId).ToList();
            var stocks = await db.EshopStocks.Where(t=>t.IdProduct == productId && t.IdProductAttribute == attributeId).ToListAsync();
            var stockAvailable = await db.EshopStockAvailables.FirstOrDefaultAsync(t => t.IdProduct == productId && t.IdProductAttribute == attributeId).ConfigureAwait(false);
            var prodInfo = await db.EshopProducts.FirstOrDefaultAsync(t => t.IdProduct == productId).ConfigureAwait(false);

            var idCountryDefaultConfigration = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.IdShop == shopId && t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);


            var prodTaxGroup = await db.EshopTaxRules.FirstOrDefaultAsync(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value).ConfigureAwait(false);
            var prodTax = await db.EshopTaxes.FirstOrDefaultAsync(t => t.IdTax == prodTaxGroup.IdTax).ConfigureAwait(false);

            var svcAvailable = await db.EshopProductServices.Where(t => t.ProductServiceLinks.FirstOrDefault(s=>s.IdProduct == productId && s.IdProductAttribute == attributeId) != null).ToListAsync().ConfigureAwait(false);
            var svcTypes = svcAvailable.Select(s => s.IdServiceType);
            var svcProducts = svcAvailable.Select(s => s.IdProductService);
            var svcLinks = await db.EshopProductServiceLinks.Where(t=>t.IdProduct == productId).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypes = await db.EshopServiceTypes.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypesLangs = await db.EshopServiceTypeLangs.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var eshopCartServices = await db.EshopCartProductServices.Where(t => t.IdCart == cart.CartInfo.IdCart).ToListAsync().ConfigureAwait(false);
            var svcShop = await db.EshopProductServiceShops.Where(t=>svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var ranges = await db.EshopProductServicePriceRanges.Where(t=> svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var taxRulesGroups = await db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync().ConfigureAwait(false);
            var taxRules = await db.EshopTaxRules.Where(t=>taxRulesGroups.Select(s=>s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync().ConfigureAwait(false);    
            var taxes = await db.EshopTaxes.Where(t=>taxRules.Select(s=>(long)s.IdTax).Contains(t.IdTax)).ToListAsync().ConfigureAwait(false);
            var currencyDefault = await db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == cart.CartInfo.IdShop).ConfigureAwait(false);
           
            var accessories = await db.EshopAccessories.Where(t => t.IdProduct1 == productId || t.IdProduct2 == productId).ToListAsync();
            var lstProdIds = accessories.Where(s => s.IdProduct1 != productId).Select(t => t.IdProduct1).ToList();
            var lstProdIds2 = accessories.Where(s => s.IdProduct2 != productId).Select(t => t.IdProduct2).ToList();
            lstProdIds.AddRange(lstProdIds2);
            lstProdIds = lstProdIds.Take(3).ToList();
            var accProducts = await db.EshopProducts.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accLangs = await db.EshopProductLangs.Where(t => t.IdShop == cart.CartInfo.IdShop && lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accStock = await db.EshopStocks.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();
            var accStockAvailable = await db.EshopStockAvailables.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();
            var accTaxesRules = await db.EshopTaxRules.Where(t => t.IdCountry.ToString() == idCountryDefaultConfigration.Value && accProducts.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync().ConfigureAwait(false);
            var accTaxes = await db.EshopTaxes.Where(t=>accTaxesRules.Select(s=>(long)s.IdTax).Contains(t.IdTax)).ToListAsync().ConfigureAwait(false);

            var specialPrices = await db.EshopSpecificPrices.Where(t => t.IdShop == shopId && (t.IdCurrency == 0 || t.IdCurrency == currencyDefault.IdCurrency)).ToListAsync().ConfigureAwait(false);
            
            if (prods == null || !prods.Any())
            {
                EshopCartProduct product = new EshopCartProduct();
                product.DateAdd = DateTime.Now;
                product.Quantity = quantity;
                product.IdShop = shopId;
                product.IdCart = cart.CartInfo.IdCart;
                product.IdProductAttribute = attributeId;
                var prodDb = cart.Products.FirstOrDefault();
                if (prodDb != null)
                {
                    product.IdAddressDelivery = prodDb.Item.IdAddressDelivery;
                    product.IdCustomization = prodDb.Item.IdCustomization;
                   
                }
                CartItem newProd = new CartItem();
                newProd.Item = product;
                newProd.Tax = prodTax;
                var langs = await db.EshopLangs.ToListAsync();
                var prodLangs = await db.EshopProductServiceLangs.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync();
                newProd.ProductNames = new Dictionary<string, string>();
                if (prodInfo != null)
                {
                    var prices = IPriceCalculationForProduct.CalculatePricesForProduct(prodInfo, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, specialPrices);
                    newProd.UnitPrice = prices.Item1;
                    newProd.ProductUnitPrice = prices.Item2;
                    var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup);
                    var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
                    newProd.Tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
                }

                newProd.ImageUrl = await GetImageUrl(db,productId).ConfigureAwait(false);


                #region Services Handling
                newProd.AvailableServices = new List<ProductServiceOption>();

                foreach (var svcAvail in svcAvailable)
                {
                    var shopSvcItem = svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService);

                    var taxRule = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == shopSvcItem?.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration?.Value);
                    var tax = taxes.FirstOrDefault(t => t.IdTax == taxRule?.IdTax);
                    var prices = await GetPricesForServiceForProduct(svcAvail, svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService && t.IdShop == cart.CartInfo.IdShop),
                        ranges, prodInfo, tax, currencyDefault.IdCurrency).ConfigureAwait(false);

                    ProductServiceOption Option = new ProductServiceOption() { ServiceType = svcAvailableTypes.FirstOrDefault(t => t.IdServiceType == svcAvail.IdServiceType),
                        Service = svcAvail, Langs = prodLangs, TypeLangs = svcAvailableTypesLangs, Link = svcLinks.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService),
                        PriceTaxExcl = prices.Item1, PriceTaxIncl = prices.Item2 };
                    
                    newProd.AvailableServices.Add(Option);
                }


                List<CartItemService> listServices = new List<CartItemService>();
                foreach(var cartSvc in eshopCartServices)
                {
                    ProductServiceOption? option = newProd.AvailableServices.FirstOrDefault(x => x.Service.IdProductService == cartSvc.ProductServiceLink.IdProductService);
                    CartItemService item = new CartItemService() { Info = cartSvc, Service = option }; 
                    listServices.Add(item);  
                }
                newProd.SelectedServices = new CartLineServices() { Services = listServices, AvailableServices = newProd.AvailableServices, Parent = product };

                #endregion

                #region Stock + Accessories
                newProd.StockInfo = new List<Stock>();
                foreach(var stock in stocks)
                {
                    var stockInfo = new Stock();
                    stockInfo.StockInfo = stock;
                    stockInfo.StockAvailable = stockAvailable;
                    stockInfo.StockMovements = new List<StockMovement>();
                    stockInfo.Warehouse = null;
                    newProd.StockInfo.Add(stockInfo);
                }
                
                
                newProd.RelatedProducts = new List<Model.RelatedProduct>();
                foreach(var accessory in accProducts)
                {
                    Model.RelatedProduct prod = new Model.RelatedProduct();
                    prod.Product = accessory;
                    var accPrices = IPriceCalculationForProduct.CalculatePricesForProduct(accessory, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, specialPrices);
                    prod.ProductUnitPrice = accPrices.Item1;
                    prod.UnitPrice = accPrices.Item2;
                    var taxRuleGroup = accTaxesRules.FirstOrDefault(t=>t.IdTaxRulesGroup == accessory.IdTaxRulesGroup);
                    prod.Tax = accTaxes.FirstOrDefault(t => t.IdTax == (long) taxRuleGroup.IdTax);
                    prod.Names = accLangs.Where(t=>t.IdProduct == accessory.IdProduct && t.IdShop == shopId).ToList();
                    prod.StockInfo = new List<Stock>();
                    foreach (var stock in accStock)
                    {
                        var stockInfo = new Stock();
                        stockInfo.StockInfo = stock;
                        stockInfo.StockAvailable = accStockAvailable.FirstOrDefault(t=>t.IdProduct == accessory.IdProduct && t.IdShop == shopId);
                        stockInfo.StockMovements = new List<StockMovement>();
                        stockInfo.Warehouse = null;
                        prod.StockInfo.Add(stockInfo);
                    }
                    prod.ImageUrl = await GetImageUrl(db, accessory.IdProduct).ConfigureAwait(false);
                    newProd.RelatedProducts.Add(prod);
                }
                #endregion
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
                db.Update<EshopCartProduct>(prodItem);
                if (prodItem != null)
                {
                    prodItem.Quantity = quantity;
                    if(prodItem.Quantity == 0)
                    {
                        db.Set<EshopCartProduct>().Remove(prodItem);
                        cart.Products.Remove(prods.FirstOrDefault(t => t.Item.IdProduct == prodItem.IdProduct));
                    }
                }
            }
            await db.SaveChangesAsync(cancellationToken);
            return cart;
        }
        public async Task<Blazor.Shop.Model.LogicalEntities.Cart> AddProductToCartWithQuantity(string sessionId, long shopId, long productId, long attributeId, long quantity, CancellationToken cancellationToken = default)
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
            var prods = cart.Products.Where(t => t.Item.IdProduct == productId && t.Item.IdProductAttribute == attributeId).ToList();
            var prodInfo = await db.EshopProducts.FirstOrDefaultAsync(t=>t.IdProduct == productId).ConfigureAwait(false);

            var stocks = await db.EshopStocks.Where(t => t.IdProduct == productId && t.IdProductAttribute == attributeId).ToListAsync();
            var stockAvailable = await db.EshopStockAvailables.FirstOrDefaultAsync(t => t.IdProduct == productId && t.IdProductAttribute == attributeId).ConfigureAwait(false);

            var svcAvailable = await db.EshopProductServices.Where(t => t.ProductServiceLinks.FirstOrDefault(s => s.IdProduct == productId && s.IdProductAttribute == attributeId) != null).ToListAsync().ConfigureAwait(false);

            var svcTypes = svcAvailable.Select(s => s.IdServiceType);
            var svcProducts = svcAvailable.Select(s => s.IdProductService);
            var svcLinks = await db.EshopProductServiceLinks.Where(t => t.IdProduct == productId).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypes = await db.EshopServiceTypes.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypesLangs = await db.EshopServiceTypeLangs.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var eshopCartServices = await db.EshopCartProductServices.Where(t => t.IdCart == cart.CartInfo.IdCart).ToListAsync().ConfigureAwait(false);
            var svcShop = await db.EshopProductServiceShops.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var ranges = await db.EshopProductServicePriceRanges.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var taxRulesGroups = await db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync().ConfigureAwait(false);
            var taxRules = await db.EshopTaxRules.Where(t => taxRulesGroups.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync().ConfigureAwait(false);
            var taxes = await db.EshopTaxes.Where(t => taxRules.Select(s => (long)s.IdTax).Contains(t.IdTax)).ToListAsync().ConfigureAwait(false);
            var currencyDefault = await db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == cart.CartInfo.IdShop).ConfigureAwait(false);
            var idCountryDefaultConfigration = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);

            var accessories = await db.EshopAccessories.Where(t => t.IdProduct1 == productId || t.IdProduct2 == productId).ToListAsync();
            var lstProdIds = accessories.Where(s => s.IdProduct1 != productId).Select(t => t.IdProduct1).ToList();
            var lstProdIds2 = accessories.Where(s => s.IdProduct2 != productId).Select(t => t.IdProduct2).ToList();
            lstProdIds.AddRange(lstProdIds2);
            lstProdIds = lstProdIds.Take(3).ToList();
            var accProducts = await db.EshopProducts.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accLangs = await db.EshopProductLangs.Where(t => t.IdShop == cart.CartInfo.IdShop && lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accStock = await db.EshopStocks.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();
            var accStockAvailable = await db.EshopStockAvailables.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();

            var lstSpecific = await db.EshopSpecificPrices.Where(t=>t.IdShop == 0 || t.IdShop == shopId).ToListAsync().ConfigureAwait(false);

            if (prods == null || !prods.Any())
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

                var prodLangs = await db.EshopProductServiceLangs.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync();

                if (prodInfo != null)
                {
                    var prices = IPriceCalculationForProduct.CalculatePricesForProduct(prodInfo, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, lstSpecific);
                    newProd.UnitPrice = prices.Item1;
                    newProd.ProductUnitPrice = prices.Item2;
                    var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup);
                    var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
                    newProd.Tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
                }

                newProd.ProductNames = new Dictionary<string, string>();
                newProd.ImageUrl = await GetImageUrl(db, productId).ConfigureAwait(false);

                #region Services Handling
                newProd.AvailableServices = new List<ProductServiceOption>();

                foreach (var svcAvail in svcAvailable)
                {
                    var shopSvcItem = svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService);

                    var taxRule = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == shopSvcItem?.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration?.Value);
                    var tax = taxes.FirstOrDefault(t => t.IdTax == taxRule?.IdTax);
                    var prices = await GetPricesForServiceForProduct(svcAvail, svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService && t.IdShop == cart.CartInfo.IdShop),
                        ranges, prodInfo, tax, currencyDefault.IdCurrency).ConfigureAwait(false);

                    ProductServiceOption Option = new ProductServiceOption()
                    {
                        ServiceType = svcAvailableTypes.FirstOrDefault(t => t.IdServiceType == svcAvail.IdServiceType),
                        Service = svcAvail,
                        Langs = prodLangs,
                        TypeLangs = svcAvailableTypesLangs,
                        Link = svcLinks.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService),
                        PriceTaxExcl = prices.Item1,
                        PriceTaxIncl = prices.Item2
                    };

                    newProd.AvailableServices.Add(Option);
                }


                List<CartItemService> listServices = new List<CartItemService>();
                foreach (var cartSvc in eshopCartServices)
                {
                    ProductServiceOption? option = newProd.AvailableServices.FirstOrDefault(x => x.Service.IdProductService == cartSvc.ProductServiceLink.IdProductService);
                    CartItemService item = new CartItemService() { Info = cartSvc, Service = option };
                    listServices.Add(item);
                }
                newProd.SelectedServices = new CartLineServices() { Services = listServices, AvailableServices = newProd.AvailableServices, Parent = product };

                #endregion

                #region Stock + Accessories
                newProd.StockInfo = new List<Stock>();
                foreach (var stock in stocks)
                {
                    var stockInfo = new Stock();
                    stockInfo.StockInfo = stock;
                    stockInfo.StockAvailable = stockAvailable;
                    stockInfo.StockMovements = new List<StockMovement>();
                    stockInfo.Warehouse = null;
                    newProd.StockInfo.Add(stockInfo);
                }


                newProd.RelatedProducts = new List<Model.RelatedProduct>();
                foreach (var accessory in accProducts)
                {
                    Model.RelatedProduct prod = new Model.RelatedProduct();
                    var prices = IPriceCalculationForProduct.CalculatePricesForProduct(accessory, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, lstSpecific);
                    prod.UnitPrice = prices.Item2;
                    prod.ProductUnitPrice = prices.Item1;
                    prod.Product = accessory;
                    prod.Names = accLangs.Where(t => t.IdProduct == accessory.IdProduct && t.IdShop == shopId).ToList();
                    prod.StockInfo = new List<Stock>();
                    foreach (var stock in accStock)
                    {
                        var stockInfo = new Stock();
                        stockInfo.StockInfo = stock;
                        stockInfo.StockAvailable = accStockAvailable.FirstOrDefault(t => t.IdProduct == accessory.IdProduct && t.IdShop == shopId);
                        stockInfo.StockMovements = new List<StockMovement>();
                        stockInfo.Warehouse = null;
                        prod.StockInfo.Add(stockInfo);
                    }
                    prod.ImageUrl = await GetImageUrl(db, accessory.IdProduct).ConfigureAwait(false);
                    newProd.RelatedProducts.Add(prod);
                }
                #endregion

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
                db.Update<EshopCartProduct>(prodItem);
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
            var cartRules = await db.Set<EshopCartCartRule>().AsNoTracking().Where(t=>t.IdCart == eshopCart.IdCart).ToListAsync().ConfigureAwait(false);
            var idsCartRules = cartRules.Select(s => s.IdCartRule);
            var rules = await db.Set<EshopCartRule>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToListAsync().ConfigureAwait(false);
            var langRules = await db.Set<EshopCartRuleLang>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToListAsync().ConfigureAwait(false);
            var productRules = await db.Set<EshopCartRuleProductRuleGroup>().AsNoTracking().Where(t => idsCartRules.Contains(t.IdCartRule)).ToListAsync().ConfigureAwait(false);
            var shops = await db.Set<EshopCartRuleShop>().AsNoTracking().Where(t=> idsCartRules.Contains(t.IdCartRule)).ToListAsync().ConfigureAwait(false);
            var combinations = await db.Set<EshopCartRuleCombination>().AsNoTracking().Where(t=> idsCartRules.Contains(t.IdCartRule1) || idsCartRules.Contains(t.IdCartRule2)).ToListAsync().ConfigureAwait(false); ;
            var cartProducts = await db.Set<EshopCartProduct>().Where(t => t.IdCart == eshopCart.IdCart).ToListAsync().ConfigureAwait(false);
            var prodIds = cartProducts.Select(t => t.IdProduct).ToList();
            var productNames = await db.Set<EshopProductLang>().AsNoTracking().Where(t => prodIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var langs = await db.EshopLangs.ToListAsync();
            var prodsData = await db.Set<EshopProduct>().AsNoTracking().Where(t => prodIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);

            
            var stocks = await db.EshopStocks.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync();
            var stockAvailable = await db.EshopStockAvailables.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);

            // var svcAvailable = await db.EshopProductServices.Where(t => t.ProductServiceLinks.FirstOrDefault(s => s.IdProduct == productId && s.IdProductAttribute == attributeId) != null).ToListAsync().ConfigureAwait(false);


            var svcAvailable = await db.EshopProductServices.Where(t => t.ProductServiceLinks.FirstOrDefault(s => prodsData.Select(x => x.IdProduct).Contains(s.IdProduct)) != null).ToListAsync().ConfigureAwait(false);
            var svcTypes = svcAvailable.Select(s => s.IdServiceType);
            var svcProducts = svcAvailable.Select(s => s.IdProductService);
            var svcLinks = await db.EshopProductServiceLinks.Where(t => prodIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypes = await db.EshopServiceTypes.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var svcAvailableTypesLangs = await db.EshopServiceTypeLangs.Where(t => svcTypes.Contains(t.IdServiceType)).ToListAsync().ConfigureAwait(false);
            var svcLangs = await db.EshopProductServiceLangs.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var eshopCartServices = await db.EshopCartProductServices.Where(t => t.IdCart == eshopCart.IdCart).ToListAsync().ConfigureAwait(false);
            var svcShop = await db.EshopProductServiceShops.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var ranges = await db.EshopProductServicePriceRanges.Where(t => svcProducts.Contains(t.IdProductService)).ToListAsync().ConfigureAwait(false);
            var taxRulesGroups = await db.EshopTaxRulesGroups.Where(t => t.Active == 1).ToListAsync().ConfigureAwait(false);
            var taxRules = await db.EshopTaxRules.Where(t => taxRulesGroups.Select(s => s.IdTaxRulesGroup).Contains(t.IdTaxRulesGroup)).ToListAsync().ConfigureAwait(false);
            var taxes = await db.EshopTaxes.Where(t => taxRules.Select(s => (long)s.IdTax).Contains(t.IdTax)).ToListAsync().ConfigureAwait(false);
            var currencyDefault = await db.EshopCurrencyShops.FirstOrDefaultAsync(t => t.ConversionRate == 1 && t.IdShop == eshopCart.IdShop).ConfigureAwait(false);
            var idCountryDefaultConfigration = await db.EshopConfigurations.FirstOrDefaultAsync(t => t.Name == "PS_COUNTRY_DEFAULT").ConfigureAwait(false);

            var accessories = await db.EshopAccessories.Where(t => prodIds.Contains(t.IdProduct1) || prodIds.Contains(t.IdProduct2)).ToListAsync();

            var lstProdIds = accessories.Where(s => !prodIds.Contains(s.IdProduct1)).Select(t => t.IdProduct1).ToList();
            var lstProdIds2 = accessories.Where(s => !prodIds.Contains(s.IdProduct2)).Select(t => t.IdProduct2).ToList();
            lstProdIds.AddRange(lstProdIds2);


            var accProducts = await db.EshopProducts.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accLangs = await db.EshopProductLangs.Where(t => t.IdShop == eshopCart.IdShop && lstProdIds.Contains(t.IdProduct)).ToListAsync().ConfigureAwait(false);
            var accStock = await db.EshopStocks.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();
            var accStockAvailable = await db.EshopStockAvailables.Where(t => lstProdIds.Contains(t.IdProduct)).ToListAsync();

            var lstSpecific = await db.EshopSpecificPrices.Where(t => t.IdShop == 0 || t.IdShop == shopId).ToListAsync().ConfigureAwait(false);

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
                
                cProd.ImageUrl = await GetImageUrl(db, prod.IdProduct);
                var prodInfo = prodsData.FirstOrDefault(t => t.IdProduct == prod.IdProduct);

                if (prodInfo != null)
                {
                    var prices = IPriceCalculationForProduct.CalculatePricesForProduct(prodInfo, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, lstSpecific);
                    cProd.UnitPrice = prices.Item1;
                    cProd.ProductUnitPrice = prices.Item2;
                    var prodGroup = taxRulesGroups.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup);
                    var ruleProdTax = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == prodInfo.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration.Value);
                    cProd.Tax = taxes.FirstOrDefault(t => t.IdTax == ruleProdTax.IdTax && t.Active == 1);
                }

                #region Services Handling
                cProd.AvailableServices = new List<ProductServiceOption>();
               
                foreach (var svcAvail in svcAvailable.Where(t=>t.ProductServiceLinks.FirstOrDefault(x=>x.IdProduct == prod.IdProduct) != null).ToList())
                {
                    var shopSvcItem = svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService);

                    var taxRule = taxRules.FirstOrDefault(t => t.IdTaxRulesGroup == shopSvcItem?.IdTaxRulesGroup && t.IdCountry.ToString() == idCountryDefaultConfigration?.Value);
                    var tax = taxes.FirstOrDefault(t => t.IdTax == taxRule?.IdTax && t.Active == 1);
                    var prices = await GetPricesForServiceForProduct(svcAvail, svcShop.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService && t.IdShop == eshopCart.IdShop),
                        ranges, prodInfo, tax, currencyDefault.IdCurrency).ConfigureAwait(false);

                    ProductServiceOption Option = new ProductServiceOption()
                    {
                        ServiceType = svcAvailableTypes.FirstOrDefault(t => t.IdServiceType == svcAvail.IdServiceType),
                        Service = svcAvail,
                        Langs = svcLangs.Where(t=>t.IdProductService == svcAvail.IdProductService).ToList(),
                        TypeLangs = svcAvailableTypesLangs,
                        Link = svcLinks.FirstOrDefault(t => t.IdProductService == svcAvail.IdProductService),
                        PriceTaxExcl = prices.Item1,
                        PriceTaxIncl = prices.Item2
                    };

                    cProd.AvailableServices.Add(Option);
                }


                List<CartItemService> listServices = new List<CartItemService>();
                foreach (var cartSvc in eshopCartServices)
                {
                    ProductServiceOption? option = cProd.AvailableServices.FirstOrDefault(x => x.Service.IdProductService == cartSvc.ProductServiceLink.IdProductService);
                    CartItemService item = new CartItemService() { Info = cartSvc, Service = option };
                    listServices.Add(item);
                }
                cProd.SelectedServices = new CartLineServices() { Services = listServices, AvailableServices = cProd.AvailableServices, Parent = prod };

                #endregion

                #region Stock + Accessories
                cProd.StockInfo = new List<Stock>();
                foreach (var stock in stocks.Where(t=>t.IdProduct == prod.IdProduct && t.IdProductAttribute == prod.IdProductAttribute))
                {
                    var stockInfo = new Stock();
                    stockInfo.StockInfo = stock;
                    stockInfo.StockAvailable = stockAvailable.FirstOrDefault(t => t.IdProduct == prod.IdProduct && t.IdProductAttribute == prod.IdProductAttribute);
                    stockInfo.StockMovements = new List<StockMovement>();
                    stockInfo.Warehouse = null;
                    cProd.StockInfo.Add(stockInfo);
                }


                cProd.RelatedProducts = new List<Model.RelatedProduct>();
                var accessoriesForProduct = accessories.Where(t => t.IdProduct1 == prod.IdProduct || t.IdProduct2 == prod.IdProduct).ToList();
                var lstProdSingleIds = accessoriesForProduct.Where(s => s.IdProduct1 != prod.IdProduct).Select(t => t.IdProduct1).ToList();
                var lstProdSingleIds2 = accessoriesForProduct.Where(s => s.IdProduct2 != prod.IdProduct).Select(t => t.IdProduct2).ToList();
                lstProdSingleIds.AddRange(lstProdSingleIds2);
                lstProdSingleIds = lstProdSingleIds.Take(3).ToList();
                var setOfAccessories = accProducts.Where(t => lstProdSingleIds.Contains(t.IdProduct));
                foreach (var accessory in setOfAccessories)
                {
                    Model.RelatedProduct prd = new Model.RelatedProduct();
                    var prices = IPriceCalculationForProduct.CalculatePricesForProduct(accessory, shopId, currencyDefault.IdCurrency, idCountryDefaultConfigration.Value, lstSpecific);
                    prd.UnitPrice = prices.Item2;
                    prd.ProductUnitPrice = prices.Item1;
                    prd.Product = accessory;
                    prd.Names = accLangs.Where(t => t.IdProduct == accessory.IdProduct && t.IdShop == shopId).ToList();
                    prd.StockInfo = new List<Stock>();
                    foreach (var stock in accStock)
                    {
                        var stockInfo = new Stock();
                        stockInfo.StockInfo = stock;
                        stockInfo.StockAvailable = accStockAvailable.FirstOrDefault(t => t.IdProduct == accessory.IdProduct && t.IdShop == shopId);
                        stockInfo.StockMovements = new List<StockMovement>();
                        stockInfo.Warehouse = null;
                        prd.StockInfo.Add(stockInfo);
                    }
                    prd.ImageUrl = await GetImageUrl(db, accessory.IdProduct).ConfigureAwait(false);
                    cProd.RelatedProducts.Add(prd);
                }
                #endregion

                foreach (var langName in langNames)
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
