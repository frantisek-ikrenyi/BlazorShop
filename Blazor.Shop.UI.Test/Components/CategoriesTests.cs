using Blazor.Shop.Admin.Components.Categories;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Shop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MudBlazor;
using MudBlazor.Services;
using Moq;
using NUnit.Framework;

namespace Blazor.Shop.UI.Admin.Test.Components
{
    [TestFixture]
    public class CategoriesTests
    {
        private BunitContext? _bunit;
        private Mock<ICategoryService>? _catServiceMock;
        private Mock<IShopService>? _shopServiceMock;
        private Mock<ILanguageService>? _languageServiceMock;

        [SetUp]
        public void SetUp()
        {
            _bunit = new BunitContext();
            _bunit.Services.AddLogging();
            ((IServiceCollection)_bunit.Services).AddMudServices();
            _bunit.JSInterop.Mode = JSRuntimeMode.Loose;

            _catServiceMock = new Mock<ICategoryService>();
            _shopServiceMock = new Mock<IShopService>();
            _languageServiceMock = new Mock<ILanguageService>();

            _bunit.Services.AddScoped(_ => _catServiceMock!.Object);
            _bunit.Services.AddScoped(_ => _shopServiceMock!.Object);
            _bunit.Services.AddScoped(_ => _languageServiceMock!.Object);

            SeedMocks();
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_bunit is not null)
                await _bunit.DisposeAsync();
        }

        private void SeedMocks()
        {
            var shop1 = new Blazor.Shop.Model.LogicalEntities.Shop
            {
                ShopInfo = new EshopShop
                {
                    IdShop = 1,
                    Name = "Test Shop",
                    Active = 1
                }
            };

            var lang1 = new Language
            {
                Lang = new EshopLang
                {
                    IdLang = 1,
                    Name = "English",
                    Active = 1,
                    IsoCode = "en"
                }
            };

            var cat1 = new Category
            {
                CategoryInfo = new EshopCategory
                {
                    IdCategory = 1,
                    IdParent = 0,
                    Active = 1,
                    Position = 1
                },
                CategoryLangs = new List<EshopCategoryLang>
                {
                    new EshopCategoryLang
                    {
                        IdCategory = 1, IdShop = 1, IdLang = 1, Name = "Root Category",
                        LinkRewrite = "root-category"
                    }
                },
                CategoryShops = new List<EshopCategoryShop>
                {
                    new EshopCategoryShop { IdCategory = 1, IdShop = 1, Position = 1 }
                },
                GroupInfos = new List<EshopCategoryGroup>()
            };

            var cat2 = new Category
            {
                CategoryInfo = new EshopCategory
                {
                    IdCategory = 2,
                    IdParent = 1,
                    Active = 1,
                    Position = 2
                },
                CategoryLangs = new List<EshopCategoryLang>
                {
                    new EshopCategoryLang
                    {
                        IdCategory = 2, IdShop = 1, IdLang = 1, Name = "Electronics",
                        LinkRewrite = "electronics"
                    }
                },
                CategoryShops = new List<EshopCategoryShop>
                {
                    new EshopCategoryShop { IdCategory = 2, IdShop = 1, Position = 2 }
                },
                GroupInfos = new List<EshopCategoryGroup>()
            };

            var cat3 = new Category
            {
                CategoryInfo = new EshopCategory
                {
                    IdCategory = 3,
                    IdParent = 1,
                    Active = 1,
                    Position = 3
                },
                CategoryLangs = new List<EshopCategoryLang>
                {
                    new EshopCategoryLang
                    {
                        IdCategory = 3, IdShop = 1, IdLang = 1, Name = "Computers",
                        LinkRewrite = "computers"
                    }
                },
                CategoryShops = new List<EshopCategoryShop>
                {
                    new EshopCategoryShop { IdCategory = 3, IdShop = 1, Position = 3 }
                },
                GroupInfos = new List<EshopCategoryGroup>()
            };

            _catServiceMock!.Setup(c => c.GetCategories(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Category> { cat1, cat2, cat3 });

            _catServiceMock.Setup(c => c.GetEmptyRootCategory(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Category
                {
                    CategoryInfo = new EshopCategory { IdCategory = 0, IsRootCategory = 1 },
                    CategoryLangs = new List<EshopCategoryLang>(),
                    CategoryShops = new List<EshopCategoryShop>(),
                    GroupInfos = new List<EshopCategoryGroup>()
                });

            _shopServiceMock!.Setup(s => s.GetShops(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Blazor.Shop.Model.LogicalEntities.Shop> { shop1 });

            _languageServiceMock!.Setup(l => l.GetLanguages(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Language> { lang1 });
        }

        [Test]
        public void CategoriesRendersHeadingAndToolbar()
        {
            var cut = _bunit!.Render<Categories>();

            Assert.That(cut.Markup, Does.Contain("Categories"));
            Assert.That(cut.Markup, Does.Contain("List of Categories"));
            Assert.That(cut.Markup, Does.Contain("Select Shop"));
            Assert.That(cut.Markup, Does.Contain("Select Language"));
            Assert.That(cut.Markup, Does.Contain("Add Category"));
        }

        [Test]
        public void CategoriesDisplaysSeedCategories()
        {
            var cut = _bunit!.Render<Categories>();

            Assert.That(cut.Markup, Does.Contain("Electronics"));
            Assert.That(cut.Markup, Does.Contain("Computers"));
        }

        [Test]
        public void CategoriesDisplaysShopAndLanguageDropdowns()
        {
            var cut = _bunit!.Render<Categories>();

            Assert.That(cut.Markup, Does.Contain("Test Shop"));
            Assert.That(cut.Markup, Does.Contain("English"));
        }

        [Test]
        public void AddCategoryNavigatesToEditPage()
        {
            var cut = _bunit!.Render<Categories>();

            cut.Instance.AddCategory();

            var nav = _bunit.Services.GetRequiredService<NavigationManager>();
            Assert.That(nav.Uri, Is.EqualTo("http://localhost/edit_category?IdCategory=0"));
        }
    }
}
