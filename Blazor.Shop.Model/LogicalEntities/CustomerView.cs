using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public sealed class CustomerViewData
    {
        public required CustomerInfo Customer { get; init; }
        public long LanguageId { get; init; }
        public IReadOnlyDictionary<long, string> CurrencyCodes { get; init; } =
            new Dictionary<long, string>();
        public IReadOnlyDictionary<long, string> GroupNames { get; init; } =
            new Dictionary<long, string>();
        public IReadOnlyDictionary<long, string> CountryNames { get; init; } =
            new Dictionary<long, string>();

        // Project CustomerInfo.Carts into these display rows in the source.
        public IReadOnlyList<CustomerCartRow>? Carts { get; init; }
        public IReadOnlyList<CustomerVoucherRow>? Vouchers { get; init; }
        public IReadOnlyList<CustomerEmailRow>? Emails { get; init; }
        public IReadOnlyList<CustomerConnectionRow>? Connections { get; init; }

        public string? EditCustomerUrl { get; init; }
        public string? HelpUrl { get; init; }
        public Func<long, string?>? OrderUrl { get; init; }
        public Func<string, string?>? CartUrl { get; init; }
        public Func<long, string?>? AddressUrl { get; init; }
    }

    public sealed record CustomerCartRow(
        string Id, DateTime Date, string? Carrier, decimal? Total, string? CurrencyCode);

    public sealed record CustomerVoucherRow(string Code, string? Description);

    public sealed record CustomerEmailRow(string Subject, DateTime SentOn);

    public sealed record CustomerConnectionRow(
        DateTime Date, int? PagesViewed, TimeSpan? Duration, string? Origin, string? IpAddress);
}
