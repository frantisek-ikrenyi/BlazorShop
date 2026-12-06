using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public sealed record BrowserVisitorInfo(
        string UserAgent,
        string? Platform,
        bool Javascript,
        int ScreenWidth,
        int ScreenHeight,
        int ScreenColor,
        string? LangCode,
        int ShopId,
        int Ipv4Address,
        string? ExternalReferrer
        );
}
