using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Cart;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blazor.Shop.BusinessLogic.Test
{
    public class Tests : BaseBusinessLogicTest
    {

        [SetUp]
        public async Task Setup()
        {
            await base.Setup();
        }

        [Test]
        public async Task TestCartInsert()
        {
            var cartService = provider.GetRequiredService<ICartService>();
            Model.LogicalEntities.Cart cart = new Model.LogicalEntities.Cart();
            string sessionId = Guid.NewGuid().ToString();
            cart.CartInfo = new EshopCart();
            cart.CartInfo.IdCart = Guid.NewGuid().ToString();
            cart.CartInfo.SessionId = sessionId;
            cart.CartInfo.IdShop = 1;
            cart.CartInfo.DateAdd = DateTime.UtcNow;
            cart.CartInfo.DateUpd = DateTime.UtcNow;
            cart.CartRules = new();
            cart.Products = new();
            var cartId = await cartService.InsertAsync(cart,default).ConfigureAwait(false);

            var dbCart = await cartService.GetCartFromSession(sessionId, 1, default).ConfigureAwait(false);
            Assert.That(dbCart != null, "Cart not stored in database");
        }
    }
}
