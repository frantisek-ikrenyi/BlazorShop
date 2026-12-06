using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public sealed record StorefrontVisitTarget(
    long GuestId,
    long ShopId,
    long ShopGroupId,
    long PageId,
    long? Ipv4Address = null,
    string? ExternalReferrer = null);
}
