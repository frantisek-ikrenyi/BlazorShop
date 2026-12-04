using Blazor.Shop.Admin.Components.Categories;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Group;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Shop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using MudBlazor;
using MudBlazor.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Blazor.Shop.UI.Admin.Test.Components
{
    [TestFixture]
    public class CategoryDetailTest
    {
        private BunitContext? _bunit;
        private Mock<ICategoryService>? _catServiceMock;
        private Mock<IShopService>? _shopServiceMock;
        private Mock<ILanguageService>? _languageServiceMock;
        private Mock<IGroupService>? _groupServiceMock;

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
            _groupServiceMock = new Mock<IGroupService>();

            _bunit.Services.AddScoped(_ => _catServiceMock!.Object);
            _bunit.Services.AddScoped(_ => _shopServiceMock!.Object);
            _bunit.Services.AddScoped(_ => _languageServiceMock!.Object);
            _bunit.Services.AddScoped(_ => _groupServiceMock!.Object);

            SeedMocks();
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_bunit is not null)
                await _bunit.DisposeAsync();
        }

        private IRenderedComponent<CategoryDetail> RenderWithId(int idCategory)
        {
            var nav = _bunit!.Services.GetRequiredService<NavigationManager>();
            nav.NavigateTo($"/edit_category?IdCategory={idCategory}", forceLoad: false);
            return _bunit.Render<CategoryDetail>();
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

            var group1 = new Group
            {
                EshopGroup = new EshopGroup
                {
                    IdGroup = 1,
                    Reduction = 0,
                    PriceDisplayMethod = 0,
                    ShowPrices = 0,
                    DateAdd = DateTime.Now,
                    DateUpd = DateTime.Now
                },
                EshopGroupLangs = new List<EshopGroupLang>
                {
                    new EshopGroupLang
                    {
                        IdGroup = 1,
                        IdLang = 1,
                        Name = "Customers"
                    }
                }
            };

            var group2 = new Group
            {
                EshopGroup = new EshopGroup
                {
                    IdGroup = 2,
                    Reduction = 0,
                    PriceDisplayMethod = 0,
                    ShowPrices = 0,
                    DateAdd = DateTime.Now,
                    DateUpd = DateTime.Now
                },
                EshopGroupLangs = new List<EshopGroupLang>
                {
                    new EshopGroupLang
                    {
                        IdGroup = 2,
                        IdLang = 1,
                        Name = "VIP"
                    }
                }
            };

            _catServiceMock!.Setup(c => c.GetCategory(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(cat1);

            _catServiceMock.Setup(c => c.GetEmptyCategory(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Category
                {
                    CategoryInfo = new EshopCategory { IdCategory = 0, IdParent = 0, Active = 1 },
                    CategoryLangs = new List<EshopCategoryLang>(),
                    CategoryShops = new List<EshopCategoryShop>(),
                    GroupInfos = new List<EshopCategoryGroup>()
                });

            _catServiceMock.Setup(c => c.SaveCategory(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            _shopServiceMock!.Setup(s => s.GetShops(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Blazor.Shop.Model.LogicalEntities.Shop> { shop1 });

            _languageServiceMock!.Setup(l => l.GetLanguages(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Language> { lang1 });

            _groupServiceMock!.Setup(g => g.GetAllGroups(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Group> { group1, group2 });
        }

        [Test]
        public void CategoryDetailLoadsNewCategory()
        {
            var cut = RenderWithId(0);

            Assert.That(cut.Markup, Does.Contain("Category"));
            Assert.That(cut.Markup, Does.Contain("Select Shop"));
            Assert.That(cut.Markup, Does.Contain("Select Language"));
            Assert.That(cut.Markup, Does.Contain("Test Shop"));
            Assert.That(cut.Markup, Does.Contain("English"));
            Assert.That(cut.Markup, Does.Contain("Customers"));
            Assert.That(cut.Markup, Does.Contain("VIP"));
        }

        [Test]
        public void CategoryDetailLoadsExistingCategory()
        {
            var cut = RenderWithId(1);

            Assert.That(cut.Markup, Does.Contain("Root Category"));
        }

        [Test]
        public void CategoryDetailCancelNavigatesBack()
        {
            var cut = RenderWithId(0);

            var nav = _bunit!.Services.GetRequiredService<NavigationManager>();
            cut.Instance.Cancel();

            Assert.That(nav.Uri, Is.EqualTo("http://localhost/Categories"));
        }

        [Test]
        public void CategoryDetailRendersGroupCheckboxes()
        {
            var cut = RenderWithId(0);

            Assert.That(cut.Markup, Does.Contain("Select All Groups"));
            Assert.That(cut.Markup, Does.Contain("Customers"));
            Assert.That(cut.Markup, Does.Contain("VIP"));
        }

        [Test]
        public void CategoryDetailRendersFormFields()
        {
            var cut = RenderWithId(0);

            Assert.That(cut.Markup, Does.Contain("Name"));
            Assert.That(cut.Markup, Does.Contain("Enabled"));
            Assert.That(cut.Markup, Does.Contain("Meta title"));
            Assert.That(cut.Markup, Does.Contain("Friendly URL"));
            Assert.That(cut.Markup, Does.Contain("Level Depth"));
            Assert.That(cut.Markup, Does.Contain("Group Access"));
            Assert.That(cut.Markup, Does.Contain("Cancel"));
            Assert.That(cut.Markup, Does.Contain("Save"));
        }
    }
}
