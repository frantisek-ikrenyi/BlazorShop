using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Blazor.Shop.Model.LogicalEntities;

public enum DashboardUnit { Count, Money, Percent }
public enum ForecastMetric { Traffic, Conversion, AverageCartValue, Sales }
public enum DashboardView { RecentOrders, BestSellers, MostViewed, TopSearches }

public sealed record DashboardQuery(DateOnly StartInclusive, DateOnly EndExclusive, int ForecastYear);
public sealed record DashboardMetric(string Label, decimal? Value, DashboardUnit Unit = DashboardUnit.Count);
public sealed record DashboardActivity(string Label, IReadOnlyList<DashboardMetric> Items);
public sealed record DashboardRank(string Label, int Count);

public sealed record DashboardOrder(
    long Id, string Customer, int Items, decimal TotalExcludingTax, string CurrencyCode,
    DateOnly OrderDate, string Status, string? DetailsPath = null);

public sealed record DashboardSnapshot(
    string CurrencyCode,
    IReadOnlyList<DashboardMetric> Summary,
    IReadOnlyList<DashboardActivity> Activity,
    IReadOnlyDictionary<ForecastMetric, IReadOnlyList<decimal>> Forecasts,
    IReadOnlyList<DashboardOrder> RecentOrders,
    IReadOnlyDictionary<DashboardView, IReadOnlyList<DashboardRank>> Rankings,
    bool IsDemo = false);

public interface IAdminDashboardDataSource
{
    DateOnly ShopToday { get; }
    Task<DashboardSnapshot> GetAsync(DashboardQuery query, CancellationToken cancellationToken);
}

public sealed class DemoAdminDashboardDataSource : IAdminDashboardDataSource
{
    public DateOnly ShopToday => DateOnly.FromDateTime(DateTime.UtcNow);

    public Task<DashboardSnapshot> GetAsync(DashboardQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var days = query.EndExclusive.DayNumber - query.StartInclusive.DayNumber;
        var yearFactor = Math.Clamp(1m + (query.ForecastYear - ShopToday.Year) * 0.06m, 0.5m, 2m);
        var orders = 3 * days;
        var visits = 145 * days;
        var sales = orders * 124.50m;
        var forecasts = new Dictionary<ForecastMetric, IReadOnlyList<decimal>>
        {
            [ForecastMetric.Traffic] = Monthly(3_200m * yearFactor, 140m),
            [ForecastMetric.Conversion] = Monthly(0.022m, 0.0007m),
            [ForecastMetric.AverageCartValue] = Monthly(110m, 2m),
            [ForecastMetric.Sales] = Monthly(7_500m * yearFactor, 410m)
        };

        IReadOnlyList<DashboardMetric> summary =
        [
            new("Sales", sales, DashboardUnit.Money),
            new("Orders", orders),
            new("Average cart value", sales / orders, DashboardUnit.Money),
            new("Visits", visits),
            new("Conversion rate", (decimal)orders / visits, DashboardUnit.Percent),
            new("Net profit", sales * 0.18m, DashboardUnit.Money)
        ];

        IReadOnlyList<DashboardActivity> activity =
        [
            new("Shopping carts", [new("Active in the last 30 minutes", 8)]),
            new("Currently pending",
                [new("Orders", 5), new("Returns and exchanges", 1), new("Abandoned carts", 4), new("Out-of-stock products", 3)]),
            new("Notifications", [new("New messages", 2), new("Product reviews", 1)]),
            new("Customers and newsletters",
                [new("New customers", days * 2), new("New subscriptions", days), new("Total subscribers", 128)]),
            new("Traffic", [new("Visits", visits), new("Unique visitors", days * 124)])
        ];

        var today = ShopToday;
        IReadOnlyList<DashboardOrder> recentOrders =
        [
            new(1042, "Alex Morgan", 2, 169.90m, "GBP", today, "Paid"),
            new(1041, "Jamie Taylor", 1, 66.80m, "GBP", today, "Awaiting payment"),
            new(1040, "Robin Clarke", 1, 124.50m, "GBP", today.AddDays(-1), "Shipped"),
            new(1039, "Casey Reed", 3, 212m, "GBP", today.AddDays(-1), "Cancelled")
        ];

        var rankings = new Dictionary<DashboardView, IReadOnlyList<DashboardRank>>
        {
            [DashboardView.BestSellers] = [new("Polarized light lamp", days * 2), new("PEMF minimat", days)],
            [DashboardView.MostViewed] = [new("Polarized light lamp", days * 38), new("Salt inhaler", days * 21)],
            [DashboardView.TopSearches] = [new("light therapy", days * 17), new("PEMF", days * 12)]
        };

        return Task.FromResult(new DashboardSnapshot(
            "GBP", summary, activity, forecasts, recentOrders, rankings, IsDemo: true));
    }

    private static decimal[] Monthly(decimal baseline, decimal step) =>
        Enumerable.Range(0, 12).Select(month => baseline + month * step + month % 3 * step).ToArray();
}
