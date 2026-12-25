using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Cart;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Group;
using Blazor.Shop.Services.Interfaces.HomePageSlider;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Manufacturer;
using Blazor.Shop.Services.Interfaces.PriceCalculation;
using Blazor.Shop.Services.Interfaces.Product;
using Blazor.Shop.Services.Interfaces.Shop;
using Blazor.Shop.Services.Interfaces.Supplier;
using Blazor.Shop.Services.Interfaces.Tax;
using Blazor.Shop.Services.Services.Cart;
using Blazor.Shop.Services.Services.Category;
using Blazor.Shop.Services.Services.Group;
using Blazor.Shop.Services.Services.HomePageSlider;
using Blazor.Shop.Services.Services.Language;
using Blazor.Shop.Services.Services.Manufacturer;
using Blazor.Shop.Services.Services.Product;
using Blazor.Shop.Services.Services.Shop;
using Blazor.Shop.Services.Services.Supplier;
using Blazor.Shop.Services.Services.Tax;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.BusinessLogic.Test
{
    public abstract class BaseBusinessLogicTest
    {
        protected SqliteConnection? _connection;

        protected IDbContextFactory<EshopContext> _dbEShop = null!;
        protected readonly IServiceProvider provider;

        public BaseBusinessLogicTest()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            _connection = connection;
            ServiceCollection sc = new();
            sc.Configure<DbDialectOptions>(o => o.Dialect = DbDialect.SqlLite);
            sc.AddDbContextFactory<EshopContext>(options => options.UseSqlite(connection));
            sc.AddScoped<ILanguageService, LanguageService>();
            sc.AddScoped<IShopService, ShopService>();
            sc.AddScoped<ICategoryService, CategoryService>();
            sc.AddScoped<IGroupService, GroupService>();
            sc.AddScoped<IProductService, ProductService>();
            sc.AddScoped<IProductAttributeService, ProductAttributeService>();
            sc.AddScoped<ITaxService, TaxService>();
            sc.AddScoped<IManufacturerService, ManufacturerService>();
            sc.AddScoped<ISupplierService, SupplierService>();

            sc.AddScoped<IHomePageSliderService, HomePageSliderService>();
            sc.AddScoped<ICartService, CartService>();
            this.provider = sc.BuildServiceProvider();
        }

        public async Task Setup()
        {
            await _connection.OpenAsync();
            _dbEShop = provider.GetRequiredService<IDbContextFactory<EshopContext>>();

            await using (var dbShop = await _dbEShop.CreateDbContextAsync())
            {
                await dbShop.Database.EnsureCreatedAsync();

                EshopConfiguration langDefault = new EshopConfiguration();
                langDefault.Name = "PS_LANG_DEFAULT";
                langDefault.Value = "1";
                langDefault.IdShop = 1;

                EshopConfiguration countryDefault = new EshopConfiguration();
                countryDefault.Name = "PS_COUNTRY_DEFAULT";
                countryDefault.Value = "1";
                countryDefault.IdShop = 1;
                
                EshopConfiguration carrierDefault = new EshopConfiguration();
                carrierDefault.Name = "PS_CARRIER_DEFAULT";
                carrierDefault.Value = "1";
                carrierDefault.IdShop = 1;

                EshopConfiguration shippingFreeWeight = new EshopConfiguration();
                shippingFreeWeight.Name = "PS_SHIPPING_FREE_WEIGHT";
                shippingFreeWeight.Value = "0";
                shippingFreeWeight.IdShop = 1;

                EshopConfiguration shippingFreePrice = new EshopConfiguration();
                shippingFreePrice.Name = "PS_SHIPPING_FREE_PRICE";
                shippingFreePrice.Value = "0";
                shippingFreePrice.IdShop = 1;

                await dbShop.Set<EshopConfiguration>().AddAsync(langDefault);
                await dbShop.Set<EshopConfiguration>().AddAsync(countryDefault);
                await dbShop.Set<EshopConfiguration>().AddAsync(carrierDefault);
                await dbShop.Set<EshopConfiguration>().AddAsync(shippingFreeWeight);
                await dbShop.Set<EshopConfiguration>().AddAsync(shippingFreePrice);

                EshopTaxRulesGroup group = new EshopTaxRulesGroup();
                group.IdTaxRulesGroup = 1;
                group.Name = "";
                group.Active = 1;

                EshopTaxRule rule = new EshopTaxRule();
                rule.IdTaxRulesGroup = 1;
                rule.IdTaxRule = 1;
                rule.IdTax = 1;
                rule.IdCountry = 1;
                rule.ZipcodeFrom = "";
                rule.ZipcodeTo = "";
                rule.Description = "";
                
                EshopTax tax = new EshopTax();
                tax.IdTax = 1;
                tax.Rate = 10;
                tax.Active = 1;
                
                await dbShop.Set<EshopTaxRulesGroup>().AddAsync(group);
                await dbShop.Set<EshopTaxRule>().AddAsync(rule);
                await dbShop.Set<EshopTax>().AddAsync(tax);

                EshopProduct product = new EshopProduct();
                product.IdProduct = 1;
                product.ShowPrice = 1;
                product.Price = 100;
                product.UnitPrice = 0;
                product.IdTaxRulesGroup = 1;
                product.IdShopDefault = 1;

                await dbShop.AddAsync(product);

                EshopCurrency currency = new EshopCurrency();
                currency.IdCurrency = 1;
                currency.ConversionRate = 1;
                currency.Name = "USD";
             
                await dbShop.AddAsync(currency);

                EshopCurrencyShop currShop = new EshopCurrencyShop();
                currShop.IdCurrency = 1;
                currShop.ConversionRate = 1;
                currShop.IdShop = 1;

                const string discountCode = "TEST10";

                EshopCartRule discountCodeRule = new EshopCartRule();
                discountCodeRule.Active = 1;
                discountCodeRule.Code = discountCode;
                discountCodeRule.DateAdd = DateTime.Now;
                discountCodeRule.DateFrom = DateTime.Now.AddDays(-110);
                discountCodeRule.DateTo = DateTime.Now.AddDays(110);
                discountCodeRule.Description = "";
                discountCodeRule.ReductionPercent = 10;
                discountCodeRule.IdCartRule = 1;
                discountCodeRule.Quantity = 10;
                EshopCartRuleShop ruleShop = new EshopCartRuleShop();
                ruleShop.IdShop = 1;
                ruleShop.IdCartRule = 1;
                
                await dbShop.AddAsync(discountCodeRule);
                await dbShop.AddAsync(ruleShop);
                await dbShop.AddAsync(currShop);

                EshopCountry country = new EshopCountry();
                country.IdCountry = 1;
                country.IdCurrency = 1;
                country.IdZone = 1;
                country.Active = 1;
                country.IsoCode = "USA";

                EshopDelivery delivery = new EshopDelivery();
                delivery.IdShop = 1;
                delivery.IdZone = 1;
                delivery.IdCarrier = 1;
                delivery.IdRangePrice = 0;
                delivery.IdRangeWeight = 0;
                await dbShop.AddAsync(country);
                await dbShop.AddAsync(delivery);
                await dbShop.SaveChangesAsync(default);
            }
        }
    }
}
