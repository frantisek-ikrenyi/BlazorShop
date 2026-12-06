using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Enums;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.StoreFrontVisitTracker;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Blazor.Shop.Services.Services.StoreFrontVisitTracker
{

    public class StoreFrontVisitContext : IStorefrontVisitContext
    {
        static long? FindNumber(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            Match match = Regex.Match(text, @"[0-9]+");

            return match.Success &&
                   long.TryParse(match.ValueSpan, NumberStyles.None,
                       CultureInfo.InvariantCulture, out long number)
                ? number
                : null;
        }

        private IDbContextFactory<EshopContext> _contextFactory { get; set; }
        public StoreFrontVisitContext(IDbContextFactory<EshopContext> contextFactory) 
        {
            _contextFactory = contextFactory;
        }
        public async ValueTask<StorefrontVisitTarget?> ResolveAsync(string guestUniqueId, BrowserVisitorInfo info, string path, CancellationToken cancellationToken)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var dbGuest = dbContext.EshopGuests.FirstOrDefault(t=>t.GuestUniqueId == guestUniqueId);
            var opSystem = dbContext.EshopOperatingSystems.FirstOrDefault(t => t.Name == info.Platform);
            var browser = dbContext.EshopWebBrowsers.FirstOrDefault(t => info.UserAgent.Contains(t.Name));
            var shop = dbContext.EshopShops.First(t=>t.IdShop == info.ShopId);
            var pageTypes = dbContext.EshopPageTypes;
            if(dbGuest == null)
            {
                EshopGuest guest = new EshopGuest() { GuestUniqueId = guestUniqueId };
                guest.AcceptLanguage = info.LangCode;
                guest.AdobeDirector = 0;
                guest.AdobeFlash = 0;
                guest.AppleQuicktime = 0;
                if (opSystem != null) {
                    guest.IdOperatingSystem = opSystem.IdOperatingSystem;
                }
                else
                {
                    EshopOperatingSystem operatingSystem = new EshopOperatingSystem();
                    operatingSystem.Name = info.Platform;
                    await dbContext.EshopOperatingSystems.AddAsync(operatingSystem, cancellationToken);
                    await dbContext.SaveChangesAsync(cancellationToken);
                    var opDb = dbContext.EshopOperatingSystems.First(t => t.Name == info.Platform);
                    guest.IdOperatingSystem = opDb.IdOperatingSystem;
                }
                if (browser != null) 
                {
                    guest.IdWebBrowser = browser.IdWebBrowser;
                }
                else
                {
                    var browserFamily = BrowserDetector.Parse(info.UserAgent);
                    var dbInfo = dbContext.EshopWebBrowsers.FirstOrDefault(t => t.Name.Contains(browserFamily.ToDisplayName()));
                    guest.IdWebBrowser = dbInfo != null ? dbInfo.IdWebBrowser : 0;
                }
                guest.Javascript = 1;
                guest.MobileTheme = 0;
                guest.RealPlayer = 0;
                guest.ScreenColor = 0;
                guest.ScreenResolutionX = info.ScreenWidth;
                guest.ScreenResolutionY = info.ScreenHeight;
                guest.SunJava = 0;
                guest.WindowsMedia = 0;
                await dbContext.EshopGuests.AddAsync(guest);
                await dbContext.SaveChangesAsync(cancellationToken);
                dbGuest = dbContext.EshopGuests.First(t => t.GuestUniqueId == guestUniqueId);
            }
            long pType = 0;
            foreach (var pageType in pageTypes)
            {
                if(path.Contains(pageType.Name))
                {
                    pType = pageType.IdPageType;
                    break;
                }
            }

            var page = dbContext.EshopPages.FirstOrDefault(t => t.IdPageType == pType && t.IdObject == FindNumber(path));
            long idPage = 0;
            if(page != null)
            {
                idPage = page.IdPage;
            }
            StorefrontVisitTarget result = new StorefrontVisitTarget(dbGuest.IdGuest, info.ShopId, shop.IdShopGroup, idPage, info.Ipv4Address, info.ExternalReferrer);
            return result;
        }
    }
}
