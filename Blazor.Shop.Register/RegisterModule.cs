using Blazor.Shop.Model.Db.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Blazor.Shop.Services;

using Blazor.Shop.Services.Services.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using Blazor.Shop.Model.Identity.Context;

namespace Blazor.Shop.Register
{
    public static class RegisterModule 
    {
        public static void RegisterDbConnection(this IServiceCollection services, ConfigurationManager configuration)
        {
            var dbProvider = configuration.GetValue<string>("Database:Provider")?.ToLowerInvariant();
            DbDialect dialect = DbDialect.SqlServer;
            if (dbProvider == "mysql")
            {
                dialect = DbDialect.MySql;
            }
            else if (dbProvider == "postgresql")
            {
                dialect = DbDialect.PostgreSQL;
            }
            else if (dbProvider == "oracle")
            {
                dialect = DbDialect.Oracle;
            }

            services.Configure<DbDialectOptions>(o => o.Dialect = dialect);

            if (dialect == DbDialect.MySql)
            {
                var cs = configuration.GetConnectionString("MySql");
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
            else if (dialect == DbDialect.SqlServer)
            {
                var cs = configuration.GetConnectionString("SqlServer");
                services.AddDbContextFactory<EshopContext>(opt =>
                    opt.UseSqlServer(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.SqlServer")));
                services.AddDbContext<IdentityContext>(options =>
                options.UseSqlServer(cs));
            }
            else if (dialect == DbDialect.PostgreSQL)
            {
                var cs = configuration.GetConnectionString("PostgreSql");
                services.AddDbContextFactory<EshopContext>(opt =>
                    opt.UseNpgsql(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.PostgreSql")));
                services.AddDbContext<IdentityContext>(options =>
                options.UseNpgsql(cs));
            }
            else if (dialect == DbDialect.Oracle)
            {
                var cs = configuration.GetConnectionString("Oracle");
                services.AddDbContextFactory<EshopContext>(opt =>
                    opt.UseOracle(cs, sql => sql.MigrationsAssembly("Blazor.Shop.Data.Oracle")));
                services.AddDbContext<IdentityContext>(options =>
                options.UseOracle(cs));
            }
        }

    }
}
