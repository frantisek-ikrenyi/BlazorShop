using System;
using System.Collections.Generic;
using System.Text;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;

namespace Blazor.Shop.Services.Interfaces.Cart
{
    public interface ICartService
    {
        Task<Blazor.Shop.Model.LogicalEntities.Cart> GetCartFromSession(string sessionId, long shopId, CancellationToken cancellationToken = default);

        Task<Blazor.Shop.Model.LogicalEntities.Cart> AddProductToCartWithQuantity(string sessionId, long shopId, long productId, long attributeId, long quantity, CancellationToken cancellationToken = default);

        Task<Blazor.Shop.Model.LogicalEntities.Cart> SetProductToCartWithQuantity(string sessionId, long shopId, long productId, long attributeId, long quantity, CancellationToken cancellationToken = default);

        Task<Tuple<bool,decimal,decimal,decimal>> ApplyDiscountForCart(Blazor.Shop.Model.LogicalEntities.Cart cart, String code);
        Task<List<EshopCartRule>> GetDiscountCodesAsync(long shopId, CancellationToken cancellationToken = default);
        Task<string> InsertAsync(Blazor.Shop.Model.LogicalEntities.Cart cart, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(Blazor.Shop.Model.LogicalEntities.Cart cart, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string cartId, CancellationToken cancellationToken = default);


    }
}
