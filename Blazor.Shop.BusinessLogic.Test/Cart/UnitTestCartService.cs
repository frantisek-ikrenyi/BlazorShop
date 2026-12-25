using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Cart;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blazor.Shop.BusinessLogic.Test
{
    [TestFixture]
    public class UnitTestCartService : BaseBusinessLogicTest
    {
        private const long ShopId = 1;
        private const long ProductId = 1;
        private const long AttributeId = 0;

        private ICartService cartService = null!;

        [OneTimeSetUp]
        public async Task Setup()
        {
            await base.Setup();
            cartService = provider.GetRequiredService<ICartService>();
            
        }


        #region Helper methods

        private Cart CreateCart(string? sessionId = null)
        {
            return new Cart
            {
                CartInfo = new EshopCart
                {
                    IdCart = Guid.NewGuid().ToString(),
                    SessionId = sessionId
                        ?? Guid.NewGuid().ToString(),
                    IdShop = ShopId,
                    DateAdd = DateTime.UtcNow,
                    DateUpd = DateTime.UtcNow,
                    DeliveryOption = "",
                    SecureKey = ""
                },
                CartRules = new(),
                Products = new()
            };
        }

        private async Task<Cart> InsertCartAsync(
            string? sessionId = null)
        {
            var cart = CreateCart(sessionId);

            var cartId = await cartService
                .InsertAsync(cart, default);

            Assert.That(cartId, Is.Not.Null.And.Not.Empty);

            cart.CartInfo.IdCart = cartId;

            return cart;
        }

        #endregion


        #region Cart CRUD tests

        [Test]
        public async Task TestCartInsert()
        {
            // Arrange
            var cart = CreateCart();

            // Act
            var cartId = await cartService
                .InsertAsync(cart, default);

            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            // Assert
            Assert.That(cartId, Is.Not.Null.And.Not.Empty);
            Assert.That(dbCart, Is.Not.Null,
                "Cart not stored in database");

            Assert.Multiple(() =>
            {
                Assert.That(dbCart.CartInfo.IdCart,
                    Is.EqualTo(cartId));

                Assert.That(dbCart.CartInfo.SessionId,
                    Is.EqualTo(cart.CartInfo.SessionId));

                Assert.That(dbCart.CartInfo.IdShop,
                    Is.EqualTo(ShopId));

                Assert.That(dbCart.Products, Is.Empty);
                Assert.That(dbCart.CartRules, Is.Empty);
            });
        }

        [Test]
        public async Task TestCartGetFromSession()
        {
            // Arrange
            var cart = await InsertCartAsync();

            // Act
            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            // Assert
            Assert.That(dbCart, Is.Not.Null);

            Assert.Multiple(() =>
            {
                Assert.That(dbCart.CartInfo.IdCart,
                    Is.EqualTo(cart.CartInfo.IdCart));

                Assert.That(dbCart.CartInfo.SessionId,
                    Is.EqualTo(cart.CartInfo.SessionId));

                Assert.That(dbCart.CartInfo.IdShop,
                    Is.EqualTo(ShopId));
            });
        }

        [Test]
        public async Task TestCartUpdate()
        {
            // Arrange
            var cart = await InsertCartAsync();

            var newDate = DateTime.UtcNow.AddHours(10);

            cart.CartInfo.DateUpd = newDate;

            // Act
            var result = await cartService
                .UpdateAsync(cart, default);

            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            // Assert
            Assert.That(result, Is.True,
                "Cart update failed");

            Assert.That(dbCart, Is.Not.Null);

            Assert.That(dbCart.CartInfo.DateUpd,
                Is.EqualTo(DateTime.UtcNow)
                    .Within(TimeSpan.FromSeconds(5)));
        }

        [Test]
        public async Task TestCartDelete()
        {
            // Arrange
            var cart = await InsertCartAsync();

            // Act
            var result = await cartService.DeleteAsync(
                cart.CartInfo.IdCart,
                default);

            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            // Assert
            Assert.That(result, Is.True,
                "Cart deletion failed");

            Assert.That(dbCart, Is.Null,
                "Deleted cart still exists in database");
        }

        #endregion

        #region Product tests

        [Test]
        public async Task TestCartAddProduct()
        {
            // Arrange
            var cart = await InsertCartAsync();
            const long quantity = 2;

            // Act
            var result = await cartService
                .AddProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    quantity,
                    default);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Products, Has.Count.EqualTo(1));

            var product = result.Products.Single().Item;

            Assert.Multiple(() =>
            {
                Assert.That(product.IdProduct,
                    Is.EqualTo(ProductId));

                Assert.That(product.IdProductAttribute,
                    Is.EqualTo(AttributeId));

                Assert.That(product.Quantity,
                    Is.EqualTo(quantity));
            });

            // Verify database persistence
            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            Assert.That(dbCart, Is.Not.Null);
            Assert.That(dbCart.Products, Has.Count.EqualTo(1));

            Assert.That(dbCart.Products.Single().Item.Quantity,
                Is.EqualTo(quantity));
        }

        [Test]
        public async Task TestCartAddExistingProduct()
        {
            // Arrange
            var cart = await InsertCartAsync();

            await cartService.AddProductToCartWithQuantity(
                cart.CartInfo.SessionId,
                ShopId,
                ProductId,
                AttributeId,
                2,
                default);

            // Act
            var result = await cartService
                .AddProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    3,
                    default);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result.Products, Has.Count.EqualTo(1),
                "Existing product should not be duplicated");

            Assert.That(result.Products.Single().Item.Quantity,
                Is.EqualTo(5),
                "Product quantity should be increased");
        }

        [Test]
        public async Task TestCartSetProductQuantity()
        {
            // Arrange
            var cart = await InsertCartAsync();

            await cartService.AddProductToCartWithQuantity(
                cart.CartInfo.SessionId,
                ShopId,
                ProductId,
                AttributeId,
                2,
                default);

            // Act
            var result = await cartService
                .SetProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    5,
                    default);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Products, Has.Count.EqualTo(1));

            Assert.That(result.Products.Single().Item.Quantity,
                Is.EqualTo(5),
                "Product quantity should be replaced");

            // Verify database persistence
            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            Assert.That(dbCart, Is.Not.Null);

            Assert.That(dbCart.Products.Single().Item.Quantity,
                Is.EqualTo(5));
        }

        [Test]
        public async Task TestCartSetProductQuantityToZero()
        {
            // Arrange
            var cart = await InsertCartAsync();

            await cartService.AddProductToCartWithQuantity(
                cart.CartInfo.SessionId,
                ShopId,
                ProductId,
                AttributeId,
                2,
                default);

            // Act
            var result = await cartService
                .SetProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    0,
                    default);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result.Products, Is.Empty,
                "Product with zero quantity should be removed");

            // Verify database persistence
            var dbCart = await cartService.GetCartFromSession(
                cart.CartInfo.SessionId,
                ShopId,
                default);

            Assert.That(dbCart, Is.Not.Null);
            Assert.That(dbCart.Products, Is.Empty);
        }

        #endregion

        #region Discount tests

        [Test]
        public async Task TestCartGetDiscountCodes()
        {
            // Act
            var discountCodes = await cartService
                .GetDiscountCodesAsync(ShopId, default);

            // Assert
            Assert.That(discountCodes, Is.Not.Null);

            Assert.That(
                discountCodes.Select(x => x.IdCartRule),
                Is.Unique,
                "Discount rules should not be duplicated");
        }

        [Test]
        public async Task TestCartApplyInvalidDiscount()
        {
            // Arrange
            var cart = await InsertCartAsync();

            cart = await cartService
                .AddProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    2,
                    default);

            var invalidCode = Guid.NewGuid().ToString();

            // Act
            var result = await cartService
                .ApplyDiscountForCart(cart, invalidCode);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result.Item1, Is.False,
                "Invalid discount code should be rejected");
        }

        [Test]
        public async Task TestCartApplyValidDiscount()
        {
            // Arrange
            const string discountCode = "TEST10";

            var cart = await InsertCartAsync();

            cart = await cartService
                .AddProductToCartWithQuantity(
                    cart.CartInfo.SessionId,
                    ShopId,
                    ProductId,
                    AttributeId,
                    2,
                    default);

            var discountCodes = await cartService
                .GetDiscountCodesAsync(ShopId, default);

            Assert.That(
                discountCodes.Any(x => x.Code == discountCode),
                Is.True,
                "Required test discount code does not exist");

            // Act
            var result = await cartService
                .ApplyDiscountForCart(cart, discountCode);

            // Assert
            Assert.That(result, Is.Not.Null);

            Assert.That(result.Item1, Is.True,
                "Valid discount code should be accepted");
        }

        #endregion

        #region Session isolation tests

        [Test]
        public async Task TestCartSessionIsolation()
        {
            // Arrange
            var firstCart = await InsertCartAsync();
            var secondCart = await InsertCartAsync();

            // Act
            await cartService.AddProductToCartWithQuantity(
                firstCart.CartInfo.SessionId,
                ShopId,
                ProductId,
                AttributeId,
                3,
                default);

            var firstDbCart = await cartService
                .GetCartFromSession(
                    firstCart.CartInfo.SessionId,
                    ShopId,
                    default);

            var secondDbCart = await cartService
                .GetCartFromSession(
                    secondCart.CartInfo.SessionId,
                    ShopId,
                    default);

            // Assert
            Assert.That(firstDbCart, Is.Not.Null);
            Assert.That(secondDbCart, Is.Not.Null);

            Assert.Multiple(() =>
            {
                Assert.That(firstDbCart.CartInfo.IdCart,
                    Is.Not.EqualTo(secondDbCart.CartInfo.IdCart));

                Assert.That(firstDbCart.Products,
                    Has.Count.EqualTo(1));

                Assert.That(secondDbCart.Products,
                    Is.Empty);

                Assert.That(
                    firstDbCart.Products.Single().Item.Quantity,
                    Is.EqualTo(3));
            });
        }

        #endregion
    }
}
