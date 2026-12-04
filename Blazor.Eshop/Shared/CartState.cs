using System.Collections.Immutable;

namespace Blazor.Eshop.Shared
{

    public readonly record struct CartKey(Guid SessionId, long ShopId);

    public readonly record struct CartLineKey(
        long ProductId,
        long ProductAttributeId = 0,
        long CustomizationId = 0,
        long DeliveryAddressId = 0);

    public sealed record CartLine(CartLineKey Key, int Quantity);

    public sealed record CartSnapshot(
        string? CartId,
        ImmutableArray<CartLine> Lines)
    {
        public static CartSnapshot Empty { get; } = new(null, []);

        public int ItemCount => Lines.Sum(line => line.Quantity);
    }

    public interface ICartStore
    {
        Task<CartSnapshot> CreateEmptyStore(string sessionId, long shopId, CancellationToken ct);
        // Return Empty when the session has no active cart in this shop.
        Task<CartSnapshot> LoadAsync(CartKey key, CancellationToken ct);

        // Create the cart on the first add. Increment the line atomically.
        Task<CartSnapshot> AddAsync(
            CartKey key, CartLineKey line, int quantity, CancellationToken ct);

        // Set an absolute quantity. Zero removes the line.
        Task<CartSnapshot> SetQuantityAsync(
            CartKey key, CartLineKey line, int quantity, CancellationToken ct);
    }

    public sealed class CartState(ICartStore store)
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private CartKey? _key;

        public CartSnapshot Current { get; private set; } = CartSnapshot.Empty;
        public event Action? Changed;

        public async Task InitializeAsync(
            CartKey key, CancellationToken ct = default)
        {
            await _gate.WaitAsync(ct);
            try
            {
                Current = await store.LoadAsync(key, ct);
                _key = key;
            }
            finally
            {
                _gate.Release();
            }

            Changed?.Invoke();
        }

        public Task AddAsync(
            CartLineKey line, int quantity = 1, CancellationToken ct = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            return ApplyAsync((key, token) =>
                store.AddAsync(key, line, quantity, token), ct);
        }

        public Task SetQuantityAsync(
            CartLineKey line, int quantity, CancellationToken ct = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(quantity);
            return ApplyAsync((key, token) =>
                store.SetQuantityAsync(key, line, quantity, token), ct);
        }

        private async Task ApplyAsync(
            Func<CartKey, CancellationToken, Task<CartSnapshot>> operation,
            CancellationToken ct)
        {
            await _gate.WaitAsync(ct);
            try
            {
                var key = _key ?? throw new InvalidOperationException(
                    "The cart session has not been initialized.");

                Current = await operation(key, ct);
            }
            finally
            {
                _gate.Release();
            }

            Changed?.Invoke();
        }
    }
}
