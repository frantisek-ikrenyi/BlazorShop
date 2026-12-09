using Blazor.Migration;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using System.Configuration;

Console.WriteLine("Migration Assistant For BlazorShop. Beware target data is first deleted !!!");
Console.WriteLine("Choose Source Database: 1 - SqlServer, 2 - MySql, 3 - Oracle, 4 - PostgreSql and press return:");
DbDialect source = DbDialect.SqlLite;
string dbSource = Console.ReadLine();
if(dbSource == "1")
{
    source = DbDialect.SqlServer;
}
if (dbSource == "2")
{
    source = DbDialect.MySql;
}
if (dbSource == "3")
{
    source = DbDialect.Oracle;
}
if (dbSource == "4")
{
    source = DbDialect.PostgreSQL;
}

if(source == DbDialect.SqlLite)
{
    Console.WriteLine("Incorrect Source. Ending application");
    return;
}
Console.WriteLine(source.ToString() + " was selected as source. Please add source connection string and press return:");
var cs = Console.ReadLine();
var services = new ServiceCollection();

services.Configure<DbDialectOptions>(o => o.Dialect = source);

if (source == DbDialect.MySql)
{
    services.AddDbContextFactory<EshopContext>(opt =>
        opt.UseMySql(cs, ServerVersion.AutoDetect(cs),
            my =>
            {
                my.MigrationsAssembly("Blazor.Shop.Data.MySql");
                my.SchemaBehavior(MySqlSchemaBehavior.Ignore);
            }
                ));

    services.AddDbContext<IdentityContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));
}
else if (source == DbDialect.SqlServer)
{
    services.AddDbContextFactory<EshopContext>(opt =>
        opt.UseSqlServer(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.SqlServer")));
    services.AddDbContext<IdentityContext>(options =>
    options.UseSqlServer(cs));
}
else if (source == DbDialect.PostgreSQL)
{
    services.AddDbContextFactory<EshopContext>(opt =>
        opt.UseNpgsql(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.PostgreSql")));
    services.AddDbContext<IdentityContext>(options =>
    options.UseNpgsql(cs));
}
else if (source == DbDialect.Oracle)
{
    services.AddDbContextFactory<EshopContext>(opt =>
        opt.UseOracle(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.Oracle")));
    services.AddDbContext<IdentityContext>(options =>
    options.UseOracle(cs));
}
var serviceProvider = services.BuildServiceProvider();

var appDbContext = serviceProvider.GetService<EshopContext>();

Console.WriteLine("Choose Target Database: 1 - SqlServer, 2 - MySql, 3 - Oracle, 4 - PostgreSql and press return:");
DbDialect target= DbDialect.SqlLite;
string dbTarget = Console.ReadLine();
if (dbTarget == "1")
{
    target = DbDialect.SqlServer;
}
if (dbTarget == "2")
{
    target = DbDialect.MySql;
}
if (dbTarget == "3")
{
    target = DbDialect.Oracle;
}
if (dbTarget == "4")
{
    target = DbDialect.PostgreSQL;
}

if (target == DbDialect.SqlLite)
{
    Console.WriteLine("Incorrect Target. Ending application");
    return;
}
Console.WriteLine(target.ToString() + " was selected as target. Please add target connection string and press return:");
var csTarget = Console.ReadLine();

await using var targetDb = await TargetContext.GetDbContext(csTarget, target).ConfigureAwait(false);

Console.WriteLine("Please choose objects to migrate: 1. Category, 2. Products and press return.");
var objects = Console.ReadLine();
if(objects == "1")
{
    var dataCategories = await appDbContext.EshopCategories.ToListAsync();
    var dataCatGroups = await appDbContext.EshopCategoryGroups.ToListAsync();
    var dataCatLangs = await appDbContext.EshopCategoryLangs.ToListAsync();
    var dataCatProds = await appDbContext.EshopCategoryProducts.ToListAsync();
    var dataCatShops = await appDbContext.EshopCategoryShops.ToListAsync();

    Console.WriteLine("Reading finished.");

    await targetDb.EshopCategories.ExecuteDeleteAsync();
    await targetDb.EshopCategoryLangs.ExecuteDeleteAsync();
    await targetDb.EshopCategoryProducts.ExecuteDeleteAsync();
    await targetDb.EshopCategoryShops.ExecuteDeleteAsync();
    await targetDb.EshopCategoryGroups.ExecuteDeleteAsync();

    await targetDb.EshopCategories.AddRangeAsync(dataCategories);
    await targetDb.EshopCategoryLangs.AddRangeAsync(dataCatLangs);
    await targetDb.EshopCategoryProducts.AddRangeAsync(dataCatProds);
    await targetDb.EshopCategoryShops.AddRangeAsync(dataCatShops);
    await targetDb.EshopCategoryGroups.AddRangeAsync(dataCatGroups);


    if (target == DbDialect.SqlServer)
    {
        var tableList = await TargetContext.GetChangedTablesSqlServer(targetDb, target);
        Console.WriteLine("Writing finished.");
        await targetDb.Database.OpenConnectionAsync();
        try
        {

            foreach (var table in tableList)
            {
                await targetDb.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT " + table + " ON");
            }
            try
            {
                await targetDb.SaveChangesAsync();
                Console.WriteLine("Commit finished.");
            }
            finally
            {
                foreach (var table in tableList)
                {
                    await targetDb.Database.ExecuteSqlRawAsync(
                        "SET IDENTITY_INSERT " + table + " ON");
                }
            }
        }
        finally
        {
            await targetDb.Database.CloseConnectionAsync();
        }
    }
    else
    {
        Console.WriteLine("Writing finished.");
        await targetDb.SaveChangesAsync();
        Console.WriteLine("Commit finished.");
    }
}
if(objects == "2")
{
    var prods = await appDbContext.EshopProducts.ToListAsync();
    var prodLangs = await appDbContext.EshopProductLangs.ToListAsync();
    var prodAtts = await appDbContext.EshopProductAttachments.ToListAsync();
    var prodAttComb = await appDbContext.EshopProductAttributeCombinations.ToListAsync();
    var prodImages = await appDbContext.EshopProductAttributeImages.ToListAsync();
    var prodAttLangs = await appDbContext.EshopProductAttributeLangs.ToListAsync();
    var prodAtt = await appDbContext.EshopProductAttributes.ToListAsync();
    var prodCarriers = await appDbContext.EshopProductCarriers.ToListAsync();
    var prodTaxes = await appDbContext.EshopProductCountryTaxes.ToListAsync();
    var prodDownloads = await appDbContext.EshopProductDownloads.ToListAsync();
    var prodRed = await appDbContext.EshopProductGroupReductionCaches.ToListAsync();
    var prodTabs = await appDbContext.EshopProductsProductTabs.ToListAsync();
    var prodTabLangs = await appDbContext.EshopProductTabLangs.ToListAsync();
    var prodTags = await appDbContext.EshopProductTags.ToListAsync();
    var prodSupplier = await appDbContext.EshopProductSuppliers.ToListAsync();
    var prodShops = await appDbContext.EshopProductShops.ToListAsync();
    var prodSales = await appDbContext.EshopProductSales.ToListAsync();
    var prodAttributes = await appDbContext.EshopProductAttributes.ToListAsync();

    var prodImageInfos = await appDbContext.EshopImages.ToListAsync();
    var prodImageForProd = await appDbContext.EshopEshopImageData.ToListAsync();

    Console.WriteLine("Reading finished.");

    await targetDb.EshopProducts.ExecuteDeleteAsync();
    await targetDb.EshopProductLangs.ExecuteDeleteAsync();
    await targetDb.EshopProductAttachments.ExecuteDeleteAsync();
    await targetDb.EshopProductAttributeCombinations.ExecuteDeleteAsync();
    await targetDb.EshopProductAttributeImages.ExecuteDeleteAsync();
    await targetDb.EshopProductAttributeLangs.ExecuteDeleteAsync();
    await targetDb.EshopProductAttributes.ExecuteDeleteAsync();

    await targetDb.EshopProductCarriers.ExecuteDeleteAsync();
    await targetDb.EshopProductCountryTaxes.ExecuteDeleteAsync();
    await targetDb.EshopProductDownloads.ExecuteDeleteAsync();
    await targetDb.EshopProductGroupReductionCaches.ExecuteDeleteAsync();

    await targetDb.EshopProductsProductTabs.ExecuteDeleteAsync();
    await targetDb.EshopProductTabLangs.ExecuteDeleteAsync();
    await targetDb.EshopProductTags.ExecuteDeleteAsync();
    await targetDb.EshopProductSuppliers.ExecuteDeleteAsync();
    await targetDb.EshopProductShops.ExecuteDeleteAsync();
    await targetDb.EshopProductSales.ExecuteDeleteAsync();
    await targetDb.EshopProductAttributes.ExecuteDeleteAsync();

    await targetDb.EshopProducts.AddRangeAsync(prods);
    await targetDb.EshopProductLangs.AddRangeAsync(prodLangs);
    await targetDb.EshopProductAttachments.AddRangeAsync(prodAtts);
    await targetDb.EshopProductAttributeCombinations.AddRangeAsync(prodAttComb);
    await targetDb.EshopProductAttributeImages.AddRangeAsync(prodImages);
    await targetDb.EshopProductAttributeLangs.AddRangeAsync(prodAttLangs);
    await targetDb.EshopProductAttributes.AddRangeAsync(prodAttributes);

    await targetDb.EshopProductCarriers.AddRangeAsync(prodCarriers);
    await targetDb.EshopProductCountryTaxes.AddRangeAsync(prodTaxes);
    await targetDb.EshopProductDownloads.AddRangeAsync(prodDownloads);
    await targetDb.EshopProductGroupReductionCaches.AddRangeAsync(prodRed);

    await targetDb.EshopProductsProductTabs.AddRangeAsync(prodTabs);
    await targetDb.EshopProductTabLangs.AddRangeAsync(prodTabLangs);
    await targetDb.EshopProductTags.AddRangeAsync(prodTags);
    await targetDb.EshopProductSuppliers.AddRangeAsync(prodSupplier);
    await targetDb.EshopProductShops.AddRangeAsync(prodShops);
    await targetDb.EshopProductSales.AddRangeAsync(prodSales);
    await targetDb.EshopProductAttributes.AddRangeAsync(prodAttributes);

    if (target == DbDialect.SqlServer)
    {
        var tableList = await TargetContext.GetChangedTablesSqlServer(targetDb, target);
        Console.WriteLine("Writing finished.");
        await targetDb.Database.OpenConnectionAsync();
        try
        {

            foreach (var table in tableList)
            {
                await targetDb.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT " + table + " ON");
            }
            try
            {
                await targetDb.SaveChangesAsync();
                Console.WriteLine("Commit finished.");
            }
            finally
            {
                foreach (var table in tableList)
                {
                    await targetDb.Database.ExecuteSqlRawAsync(
                        "SET IDENTITY_INSERT " + table + " ON");
                }
            }
        }
        finally
        {
            await targetDb.Database.CloseConnectionAsync();
        }
    }
    else
    {
        Console.WriteLine("Writing finished.");
        await targetDb.SaveChangesAsync();
        Console.WriteLine("Commit finished.");
    }
    await targetDb.EshopImages.ExecuteDeleteAsync();
    await targetDb.EshopImages.AddRangeAsync(prodImageInfos);
    
    if (target == DbDialect.SqlServer)
    {
        var tableList = await TargetContext.GetChangedTablesSqlServer(targetDb, target);
        Console.WriteLine("Writing finished.");
        await targetDb.Database.OpenConnectionAsync();
        try
        {

            foreach (var table in tableList)
            {
                await targetDb.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT " + table + " ON");
            }
            try
            {
                await targetDb.SaveChangesAsync();
                Console.WriteLine("Commit finished.");
            }
            finally
            {
                foreach (var table in tableList)
                {
                    await targetDb.Database.ExecuteSqlRawAsync(
                        "SET IDENTITY_INSERT " + table + " ON");
                }
            }
        }
        finally
        {
            await targetDb.Database.CloseConnectionAsync();
        }
    }
    else
    {
        Console.WriteLine("Writing finished.");
        await targetDb.SaveChangesAsync();
        Console.WriteLine("Commit finished.");
    }
    await targetDb.EshopEshopImageData.ExecuteDeleteAsync();
    await targetDb.EshopEshopImageData.AddRangeAsync(prodImageForProd);
    if (target == DbDialect.SqlServer)
    {
        var tableList = await TargetContext.GetChangedTablesSqlServer(targetDb, target);
        Console.WriteLine("Writing finished.");
        await targetDb.Database.OpenConnectionAsync();
        try
        {

            foreach (var table in tableList)
            {
                await targetDb.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT " + table + " ON");
            }
            try
            {
                await targetDb.SaveChangesAsync();
                Console.WriteLine("Commit finished.");
            }
            finally
            {
                foreach (var table in tableList)
                {
                    await targetDb.Database.ExecuteSqlRawAsync(
                        "SET IDENTITY_INSERT " + table + " ON");
                }
            }
        }
        finally
        {
            await targetDb.Database.CloseConnectionAsync();
        }
    }
    else
    {
        Console.WriteLine("Writing finished.");
        await targetDb.SaveChangesAsync();
        Console.WriteLine("Commit finished.");
    }
}

