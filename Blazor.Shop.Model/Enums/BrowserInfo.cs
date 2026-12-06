using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Enums
{
    public enum BrowserInfo
    {
        InternetExplorer,
        Mozilla,
        Chrome,
        Edge,
        Opera,
        Safari,
        DuckDuckGo,
        Other
    }

    public static class BrowserDetector
    {
        public static BrowserInfo Parse(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return BrowserInfo.Other;

            bool Has(string token) =>
                userAgent.Contains(token, StringComparison.OrdinalIgnoreCase);

            if (Has("DuckDuckGo/"))
                return BrowserInfo.DuckDuckGo;

            if (Has("Edg/") || Has("EdgA/") || Has("EdgiOS/") || Has("Edge/"))
                return BrowserInfo.Edge;

            if (Has("OPR/") || Has("Opera/") || Has("Opera Mini/") ||
                Has("Opera Mobi") || Has("OPiOS/"))
                return BrowserInfo.Opera;

            if (Has("MSIE ") || (Has("Trident/") && Has("rv:")))
                return BrowserInfo.InternetExplorer;

            if (Has("Firefox/") || Has("FxiOS/"))
                return BrowserInfo.Mozilla;

            if (Has("SamsungBrowser/") || Has("Vivaldi/") || Has("YaBrowser/"))
                return BrowserInfo.Other;

            if (Has("Chrome/") || Has("CriOS/"))
                return BrowserInfo.Chrome;

            if (Has("Safari/") && Has("Version/"))
                return BrowserInfo.Safari;

            return BrowserInfo.Other;
        }
    }

    public static class BrowserInfoExtensions
    {
        public static string ToDisplayName(this BrowserInfo browser) => browser switch
        {
            BrowserInfo.InternetExplorer => "IE",
            BrowserInfo.Mozilla => "Firefox",
            BrowserInfo.Chrome => "Chrome",
            BrowserInfo.Edge => "Microsoft Edge",
            BrowserInfo.Opera => "Opera",
            BrowserInfo.Safari => "Safari",
            BrowserInfo.DuckDuckGo => "DuckDuckGo",
            _ => "Other"
        };
    }
}
