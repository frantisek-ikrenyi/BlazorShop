using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Blazor.Shop.Data.SqlServer
{
    public class SqlServerDesignTimeFactory : IDesignTimeDbContextFactory<EshopContext>
    {
        public EshopContext CreateDbContext(string[] args)
        {
            var opts = new DbContextOptionsBuilder<EshopContext>()
                .UseSqlServer("Server=.;Database=Eshop.Blazor;Trusted_Connection=True;TrustServerCertificate=True",
                              sql => sql.MigrationsAssembly("Blazor.Shop.Data.SqlServer"))
                .Options;

            var services = new ServiceCollection()
                .Configure<DbDialectOptions>(o => o.Dialect = DbDialect.SqlServer)
                .BuildServiceProvider();

            return new EshopContext(opts, services.GetRequiredService<IOptions<DbDialectOptions>>());
        }
    }
}
