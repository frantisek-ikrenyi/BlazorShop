using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Blazor.Shop.Data.Oracle
{
    public class OracleDesignTimeFactory : IDesignTimeDbContextFactory<EshopContext>
    {
        public EshopContext CreateDbContext(string[] args)
        {
            var opts = new DbContextOptionsBuilder<EshopContext>()
                .UseOracle<EshopContext>("",
                          my => my.MigrationsAssembly("Blazor.Shop.Data.Oracle"))
                .Options;

            var services = new ServiceCollection()
                .Configure<DbDialectOptions>(o => o.Dialect = DbDialect.Oracle)
                .BuildServiceProvider();

            return new EshopContext(opts, services.GetRequiredService<IOptions<DbDialectOptions>>());
        }
    }
}
