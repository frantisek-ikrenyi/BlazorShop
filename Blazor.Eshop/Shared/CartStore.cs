using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Cart;
using Markdig.Helpers;
using System.Collections.Immutable;
using static MudBlazor.CategoryTypes;
namespace Blazor.Eshop.Shared
{
    public class CartStore : ICartStore
    {
        public ICartService cartService { get; set; }

        public CartStore(ICartService service)
        {
            cartService = service;
        }
        public async Task<CartSnapshot> CreateEmptyStore(string sessionId, long shopId, CancellationToken ct)
        {
            Cart emptyCart = new Cart();
            emptyCart.CartInfo = new Shop.Model.Db.Models.EshopCart();
            emptyCart.CartInfo.DateAdd = DateTime.Now;
            emptyCart.CartInfo.DateUpd = DateTime.Now;
            emptyCart.CartInfo.SessionId = sessionId;
            emptyCart.CartInfo.IdCart = Guid.NewGuid().ToString();
            emptyCart.CartInfo.IdShop = shopId;
            emptyCart.Products = new List<CartItem>();
            emptyCart.CartRules = new List<CartRule>();
            await cartService.InsertAsync(emptyCart,ct);
            List<CartLine> lines = new List<CartLine>();
            CartSnapshot result = new CartSnapshot(emptyCart.CartInfo.IdCart, lines.ToImmutableArray());
            return result;
        }
        public async Task<CartSnapshot> LoadAsync(CartKey key, CancellationToken ct)
        {
            var cart = await cartService.GetCartFromSession(key.SessionId.ToString(), key.ShopId, ct);
            if (cart == null)
            {
                return null;
            }
            List<CartLine> lines = new List<CartLine>();
            foreach (var item in cart.Products)
            {
                CartLineKey keyLine = new CartLineKey(ProductId: item.Item.IdProduct, ProductAttributeId: item.Item.IdProductAttribute, CustomizationId: item.Item.IdCustomization, DeliveryAddressId: item.Item.IdAddressDelivery);
                CartLine line = new CartLine(keyLine, (int)item.Item.Quantity);
                lines.Add(line);
            }

            CartSnapshot result = new CartSnapshot(cart.CartInfo.IdCart, lines.ToImmutableArray());
            return result;
        }

        // Create the cart on the first add. Increment the line atomically.
        public async Task<CartSnapshot> AddAsync(CartKey key, CartLineKey line, int quantity, CancellationToken ct)
        {
            var cartDb = await cartService.AddProductToCartWithQuantity(key.SessionId.ToString(), key.ShopId, line.ProductId, line.ProductAttributeId, quantity, ct);
            List<CartLine> lines = new List<CartLine>();
            foreach (var item in cartDb.Products)
            {
                CartLineKey keyLine = new CartLineKey(ProductId: item.Item.IdProduct, ProductAttributeId: item.Item.IdProductAttribute, CustomizationId: item.Item.IdCustomization, DeliveryAddressId: item.Item.IdAddressDelivery);
                CartLine lineS = new CartLine(keyLine, (int)item.Item.Quantity);
                lines.Add(lineS);
            }
            CartSnapshot result = new CartSnapshot(cartDb.CartInfo.IdCart, lines.ToImmutableArray());
            return result;
        }

        // Set an absolute quantity. Zero removes the line.
        public async  Task<CartSnapshot> SetQuantityAsync(CartKey key, CartLineKey line, int quantity, CancellationToken ct)
        {
            var cartDb = await cartService.SetProductToCartWithQuantity(key.SessionId.ToString(), key.ShopId, line.ProductAttributeId, line.ProductId, quantity, ct);
            List<CartLine> lines = new List<CartLine>();
            foreach (var item in cartDb.Products)
            {
                CartLineKey keyLine = new CartLineKey(ProductId: item.Item.IdProduct, ProductAttributeId: item.Item.IdProductAttribute, CustomizationId: item.Item.IdCustomization, DeliveryAddressId: item.Item.IdAddressDelivery);
                CartLine lineS = new CartLine(keyLine, (int)item.Item.Quantity);
                lines.Add(lineS);
            }
            CartSnapshot result = new CartSnapshot(cartDb.CartInfo.IdCart, lines.ToImmutableArray());
            return result;
        }
    }
}
