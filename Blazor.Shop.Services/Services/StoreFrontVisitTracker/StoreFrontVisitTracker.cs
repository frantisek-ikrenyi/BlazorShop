using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.StoreFrontVisitTracker;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Blazor.Shop.Services.Services.StoreFrontVisitTracker
{
    public sealed class StorefrontVisitTracker(
        IDbContextFactory<EshopContext> contextFactory,
        IStorefrontVisitContext visitContext,
        TimeProvider clock) : IStorefrontVisitTracker
    {
        private static readonly TimeSpan InactivityWindow = TimeSpan.FromMinutes(30);

        public async Task RecordPageViewAsync(string guestUniqueId, BrowserVisitorInfo info,
            string path, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var target = await visitContext.ResolveAsync(guestUniqueId, info, path, cancellationToken);
            if (target is null)
                return;

            // Work at whole-second precision for legacy PrestaShop schemas.
            // Keep the timestamp stable if the provider retries the transaction.
            var eventTime = DateTimeOffset.FromUnixTimeSeconds(
                clock.GetUtcNow().ToUnixTimeSeconds()).UtcDateTime;

            await using var strategyContext =
                await contextFactory.CreateDbContextAsync(cancellationToken);
            var strategy = strategyContext.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async ct =>
            {
                await using var db = await contextFactory.CreateDbContextAsync(ct);
                await using var transaction = await db.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable, ct);

                var guestExists = await db.Set<EshopGuest>()
                    .AnyAsync(guest => guest.IdGuest == target.GuestId, ct);
                if (!guestExists)
                    return;

                var pages = db.Set<EshopConnectionsPage>();
                var cutoff = eventTime - InactivityWindow;

                // Order by the most recent page view, falling back to the visit start.
                var connection = await db.Set<EshopConnection>()
                    .Where(row => row.IdGuest == target.GuestId
                        && row.IdShop == target.ShopId
                        && row.IdShopGroup == target.ShopGroupId)
                    .Select(row => new
                    {
                        Row = row,
                        LastActivity = pages
                            .Where(page => page.IdConnections == row.IdConnections)
                            .Max(page => (DateTime?)page.TimeStart) ?? row.DateAdd
                    })
                    .Where(visit => visit.LastActivity > cutoff)
                    .OrderByDescending(visit => visit.LastActivity)
                    .ThenByDescending(visit => visit.Row.IdConnections)
                    .Select(visit => visit.Row)
                    .FirstOrDefaultAsync(ct);

                if (connection is null)
                {
                    connection = new EshopConnection
                    {
                        IdGuest = target.GuestId,
                        IdShop = target.ShopId,
                        IdShopGroup = target.ShopGroupId,
                        IdPage = target.PageId,
                        DateAdd = eventTime,
                        IpAddress = target.Ipv4Address,
                        HttpReferer = target.ExternalReferrer
                    };
                    db.Add(connection);
                    await db.SaveChangesAsync(ct);
                }

                var pageAlreadyRecorded = await pages.AnyAsync(page =>
                    page.IdConnections == connection.IdConnections
                    && page.IdPage == target.PageId
                    && page.TimeStart == eventTime, ct);

                if (!pageAlreadyRecorded)
                {
                    pages.Add(new EshopConnectionsPage
                    {
                        IdConnections = connection.IdConnections,
                        IdPage = target.PageId,
                        TimeStart = eventTime
                    });
                    await db.SaveChangesAsync(ct);
                }

                await transaction.CommitAsync(ct);
            }, cancellationToken);
        }
    }

}
