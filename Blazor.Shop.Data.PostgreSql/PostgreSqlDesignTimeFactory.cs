using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Data.PostgreSql
{
    public class PostgreSqlDesignTimeFactory : IDesignTimeDbContextFactory<EshopContext>
    {
        public EshopContext CreateDbContext(string[] args)
        {
            var opts = new DbContextOptionsBuilder<EshopContext>()
                .UseNpgsql("", my => my.MigrationsAssembly("Blazor.Shop.Data.PostgreSql"))
                .Options;

            var services = new ServiceCollection()
                .Configure<DbDialectOptions>(o => o.Dialect = DbDialect.PostgreSQL)
                .BuildServiceProvider();

            return new EshopContext(opts, services.GetRequiredService<IOptions<DbDialectOptions>>());
        }
    }
}
