using Blazor.Eshop.Components;
using Blazor.Eshop.Components.Account;
using Blazor.Eshop.Services;
using Blazor.Eshop.Shared;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity.Context;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Register;
using Blazor.Shop.Services.Interfaces.Cart;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Group;
using Blazor.Shop.Services.Interfaces.HomePageSlider;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Manufacturer;
using Blazor.Shop.Services.Interfaces.Product;
using Blazor.Shop.Services.Interfaces.Shop;
using Blazor.Shop.Services.Interfaces.StoreFrontVisitTracker;
using Blazor.Shop.Services.Interfaces.Supplier;
using Blazor.Shop.Services.Interfaces.Tax;
using Blazor.Shop.Services.Interfaces.User;
using Blazor.Shop.Services.Services.Cart;
using Blazor.Shop.Services.Services.Category;
using Blazor.Shop.Services.Services.Group;
using Blazor.Shop.Services.Services.HomePageSlider;
using Blazor.Shop.Services.Services.Language;
using Blazor.Shop.Services.Services.Manufacturer;
using Blazor.Shop.Services.Services.Product;
using Blazor.Shop.Services.Services.Shop;
using Blazor.Shop.Services.Services.StoreFrontVisitTracker;
using Blazor.Shop.Services.Services.Supplier;
using Blazor.Shop.Services.Services.Tax;
using Blazor.Shop.Services.Services.User;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using MudBlazor.Services;
using PanoramicData.Blazor.Extensions;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "";
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var confManager = builder.Configuration;
var svc = builder.Services;
builder.Services.AddCascadingAuthenticationState();
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<IdentityContext>();

builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductAttributeService, ProductAttributeService>();
builder.Services.AddScoped<ITaxService, TaxService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

builder.Services.AddScoped<IHomePageSliderService, HomePageSliderService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICartStore, CartStore>();
builder.Services.AddScoped<CartCountState>();
builder.Services.AddScoped<ShopContext>();
builder.Services.AddScoped<EshopContextInfo>();
builder.Services.AddScoped<ShopContextService>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<IStorefrontVisitTracker, StorefrontVisitTracker>();
builder.Services.AddScoped<IStorefrontVisitContext, StoreFrontVisitContext>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddScoped<CartDrawerService>();

builder.Services.AddPanoramicDataBlazor();
builder.Services.AddMudServices();
builder.Services.AddServerSideBlazor(config => config.DetailedErrors = true);

builder.Services.Configure<ShopSettings>(
    builder.Configuration.GetSection("ShopSettings"));

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<IdentityContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.RegisterDbConnection(builder.Configuration);

var app = builder.Build();

var supportedCultures = new[]
{
    new CultureInfo("sk"),
    new CultureInfo("cs"),
    new CultureInfo("en-GB"),
    new CultureInfo("de")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-GB"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider()
    }
};


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRequestLocalization(localizationOptions);

app.UseAntiforgery();

app.MapStaticAssets();

app.MapGet("/set-culture", (
    string culture,
    string redirectUri,
    HttpContext context) =>
{
    var cookieValue = CookieRequestCultureProvider.MakeCookieValue(
        new RequestCulture(culture));

    context.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        cookieValue,
        new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });

    return Results.LocalRedirect(redirectUri);
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
