using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Migration
{
    public static class TargetContext
    {
        public static async Task<HashSet<string>> GetChangedTablesSqlServer(EshopContext targetDb, DbDialect target)
        {
            var sql = targetDb.GetService<ISqlGenerationHelper>();

            var identityTables = new HashSet<string>(StringComparer.Ordinal);

            foreach (var entry in targetDb.ChangeTracker.Entries())
            {
                if (entry.State != EntityState.Added ||
                    entry.Metadata.GetTableName() is not { }
                tableName)
                {
                    continue;
                }

                var schema = entry.Metadata.GetSchema();
                var table = StoreObjectIdentifier.Table(tableName, schema);

                if (target == DbDialect.SqlServer)
                {
                    var hasExplicitIdentity = entry.Properties.Any(property =>
                        SqlServerPropertyExtensions.GetValueGenerationStrategy(property.Metadata, table)
                                    == SqlServerValueGenerationStrategy.IdentityColumn &&
                        !property.IsTemporary &&
                        !Equals(property.CurrentValue, property.Metadata.Sentinel));

                    if (hasExplicitIdentity)
                        identityTables.Add(sql.DelimitIdentifier(tableName, schema));
                }
            }
            return identityTables;
        }
        public static  async Task<EshopContext> GetDbContext(string csTarget, DbDialect target)
        {
            EshopContext result = null;
            if (target == DbDialect.MySql)
            {
                var targetOptions = new DbContextOptionsBuilder<EshopContext>()
                .UseMySql(csTarget, ServerVersion.AutoDetect(csTarget))
                .Options;

                result = new EshopContext(
                   targetOptions,
                   Options.Create(new DbDialectOptions
                   {
                       Dialect = DbDialect.MySql
                   }));
            }
            if (target == DbDialect.SqlServer)
            {
                var targetOptions = new DbContextOptionsBuilder<EshopContext>()
                .UseSqlServer(csTarget)
                .Options;

                result = new EshopContext(
                   targetOptions,
                   Options.Create(new DbDialectOptions
                   {
                       Dialect = DbDialect.SqlServer
                   }));
            }
            if (target == DbDialect.Oracle)
            {
                var targetOptions = new DbContextOptionsBuilder<EshopContext>()
                .UseOracle(csTarget)
                .Options;

                result = new EshopContext(
                   targetOptions,
                   Options.Create(new DbDialectOptions
                   {
                       Dialect = DbDialect.Oracle
                   }));
            }
            if (target == DbDialect.PostgreSQL)
            {
                var targetOptions = new DbContextOptionsBuilder<EshopContext>()
                .UseNpgsql(csTarget)
                .Options;

                result = new EshopContext(
                   targetOptions,
                   Options.Create(new DbDialectOptions
                   {
                       Dialect = DbDialect.PostgreSQL
                   }));

            }
            return result;
        }
    }
}
