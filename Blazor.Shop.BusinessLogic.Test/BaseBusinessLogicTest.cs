using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Cart;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Group;
using Blazor.Shop.Services.Interfaces.HomePageSlider;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Manufacturer;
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
                var sqlScript = dbShop.Database.GenerateCreateScript();
                await dbShop.Database.EnsureCreatedAsync();
            }
        }
    }
}
