using Blazor.Shop.Model.LogicalEntities;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Blazor.Eshop.Shared
{

    public class ShopContextService
    {
        private readonly ProtectedSessionStorage _storage;
        private readonly EshopContextInfo _context;

        public ShopContextService(
            ProtectedSessionStorage storage,
            EshopContextInfo context)
        {
            _storage = storage;
            _context = context;
            _context.context = new ShopContext();
            _context.context.Language = "gb";
        }

        public EshopContextInfo Context => _context;

        public bool IsSessionIdEmpty()
        {
            return _context.context.SessionId == Guid.Empty;
        }
        public async Task LoadAsync()
        {
            var sessionId = await _storage.GetAsync<string>("sessionId");
            var language = await _storage.GetAsync<string>("language");
            var currency = await _storage.GetAsync<string>("currency");

            
            if (sessionId.Success)
                _context.context.SessionId = Guid.Parse(sessionId.Value);

            if (language.Success && !string.IsNullOrWhiteSpace(language.Value))
                _context.context.Language = language.Value;

            if (currency.Success && !string.IsNullOrWhiteSpace(currency.Value))
                _context.context.Currency = currency.Value;
        }

        public async Task SetLanguageAsync(string language)
        {
            _context.context.Language = language;
            await _storage.SetAsync("language", language);
        }

        public async Task SetCurrencyAsync(string currency)
        {
            _context.context.Currency = currency;
            await _storage.SetAsync("currency", currency);
        }

        public async Task SetSessionIdAsync(string sessionId)
        {
            _context.context.SessionId = Guid.Parse(sessionId);
            await _storage.SetAsync("sessionId", sessionId);
        }

        public async Task SetGuestUniqueId(string guestUniqueId)
        {
            _context.GuestId = guestUniqueId;
            await _storage.SetAsync("guestUniqueId", guestUniqueId);
        }
    }
}
