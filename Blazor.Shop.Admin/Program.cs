using Blazor.Shop.Admin.Components;
using Blazor.Shop.Admin.Components.Account;
using Blazor.Shop.Admin.Data;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity.Context;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Register;
using Blazor.Shop.Services.Interfaces.Category;
using Blazor.Shop.Services.Interfaces.Group;
using Blazor.Shop.Services.Interfaces.HomePageSlider;
using Blazor.Shop.Services.Interfaces.Language;
using Blazor.Shop.Services.Interfaces.Manufacturer;
using Blazor.Shop.Services.Interfaces.Product;
using Blazor.Shop.Services.Interfaces.Shop;
using Blazor.Shop.Services.Interfaces.Supplier;
using Blazor.Shop.Services.Interfaces.Tax;
using Blazor.Shop.Services.Services.Category;
using Blazor.Shop.Services.Services.Group;
using Blazor.Shop.Services.Services.HomePageSlider;
using Blazor.Shop.Services.Services.Language;
using Blazor.Shop.Services.Services.Manufacturer;
using Blazor.Shop.Services.Services.Product;
using Blazor.Shop.Services.Services.Shop;
using Blazor.Shop.Services.Services.Supplier;
using Blazor.Shop.Services.Services.Tax;
using Blazor.Shop.Services.Services.User;
using BlazorDeveloperTools;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using MudBlazor.Services;
using PanoramicData.Blazor.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddScoped<StateContainer>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductAttributeService, ProductAttributeService>();
builder.Services.AddScoped<ITaxService, TaxService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IHomePageSliderService,HomePageSliderService>();
builder.Services.AddScoped<IProductTabService, ProductTabService>();
builder.Services.AddScoped<IAdminDashboardDataSource, DemoAdminDashboardDataSource>();
builder.Services.AddPanoramicDataBlazor();
builder.Services.AddMudServices();
builder.Services.AddServerSideBlazor(config => config.DetailedErrors = true);
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddControllers();
builder.Services.AddBlazorDevTools();
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.RegisterDbConnection(builder.Configuration);

builder.Services.AddDatabaseDeveloperPageExceptionFilter();



builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<IdentityContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
