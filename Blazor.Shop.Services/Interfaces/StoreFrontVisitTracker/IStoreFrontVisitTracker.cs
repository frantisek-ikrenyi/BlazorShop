using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Blazor.Shop.Services.Interfaces.StoreFrontVisitTracker
{


    public interface IStorefrontVisitTracker
    {
        Task RecordPageViewAsync(string guestUniqueId, BrowserVisitorInfo info, string path, CancellationToken cancellationToken = default);
    }

    public interface IStorefrontVisitContext
    {
        // Resolve from server-side shop and visitor state. Return null for an
        // untracked route, a visitor who opted out, or an unknown page.
        ValueTask<StorefrontVisitTarget?> ResolveAsync(string guestUniqueId, BrowserVisitorInfo info,
            string path, CancellationToken cancellationToken);
    }
}
