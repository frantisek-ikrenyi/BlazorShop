using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Blazor.Shop.Data.MySql
{
    public class MySqlDesignTimeFactory : IDesignTimeDbContextFactory<EshopContext>
    {
        public EshopContext CreateDbContext(string[] args)
        {
            var opts = new DbContextOptionsBuilder<EshopContext>()
                .UseMySql("",
                          ServerVersion.AutoDetect(""),
                          my => my.MigrationsAssembly("Blazor.Shop.Data.MySql"))
                .Options;

            var services = new ServiceCollection()
                .Configure<DbDialectOptions>(o => o.Dialect = DbDialect.MySql)
                .BuildServiceProvider();

            return new EshopContext(opts, services.GetRequiredService<IOptions<DbDialectOptions>>());
        }
    }
}
