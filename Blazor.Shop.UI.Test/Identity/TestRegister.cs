using Blazor.Shop.Admin.Components.Account;
using Blazor.Shop.Admin.Components.Account.Pages;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity.Context;
using Blazor.Shop.Services.Services.User;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Blazor.Shop.UI.Admin.Test.Identity
{

    [TestFixture]
    public class TestRegister
    {
        const string email = "customer@example.com";
        const string password = "TestPassword123!";
        private HttpContext httpContext;
        private BunitContext? _bunit;
        private SqliteConnection? _connection;
        private IDbContextFactory<EshopContext> _dbEShop = null!;

        private Mock<ILogger<Blazor.Shop.Admin.Components.Account.Pages.Register>> _regLogger = null!;

        [SetUp]
        public async Task SetUp()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            _connection = connection;
            await connection.OpenAsync();


            var contextAccessor = new HttpContextAccessor { HttpContext = httpContext };
            _bunit = new BunitContext();
            _regLogger = new Mock<ILogger<Blazor.Shop.Admin.Components.Account.Pages.Register>>();
            _bunit.Services.AddSingleton<ILogger<Blazor.Shop.Admin.Components.Account.Pages.Register>> (_regLogger.Object);
            _bunit.Services.Configure<DbDialectOptions>(o => o.Dialect = DbDialect.SqlLite);
            _bunit.Services.AddDbContextFactory<IdentityContext>(
                options => options.UseSqlite(connection));
            _bunit.Services.AddDbContextFactory<EshopContext>(
                options => options.UseSqlite(connection));

            _bunit.Services.AddLogging();
            _bunit.Services.AddDataProtection();
            _bunit.Services.AddHttpContextAccessor();


            _bunit.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
                .AddIdentityCookies();

            _bunit.Services.AddIdentityCore<ApplicationUser>()
                .AddEntityFrameworkStores<IdentityContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            _bunit.Services.AddScoped<IdentityRedirectManager>();
            _bunit.Services.AddSingleton(
                Mock.Of<Blazored.SessionStorage.ISessionStorageService>());

            _bunit.Services.AddScoped<UserService>();
            _bunit.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
            // Resolve services only after all registrations are in place.
            httpContext = new DefaultHttpContext
            {
                RequestServices = _bunit.Services
            };
            httpContext.Request.Method = HttpMethods.Post;

            _bunit.Services.GetRequiredService<IHttpContextAccessor>().HttpContext =
                httpContext;
            var signInManager = _bunit.Services.GetRequiredService<SignInManager<ApplicationUser>>();

            signInManager.Context = httpContext;

            await using var seedScope = _bunit.Services.CreateAsyncScope();
            var db = seedScope.ServiceProvider
                .GetRequiredService<IdentityContext>();
            await db.Database.EnsureCreatedAsync();

            _dbEShop = _bunit.Services.GetRequiredService<IDbContextFactory<EshopContext>>();

            await using (var dbShop = await _dbEShop.CreateDbContextAsync())
            {
                var sqlScript = dbShop.Database.GenerateCreateScript();
                await dbShop.Database.EnsureCreatedAsync();
                await dbShop.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
            }

        }

        [TearDown]
        public async Task TearDown()
        {
            try
            {
                if (_bunit is not null)
                    await _bunit.DisposeAsync();
            }
            finally
            {
                if (_connection is not null)
                    await _connection.DisposeAsync();
            }
        }

        [Test]
        public async Task TestRegisterUserSuccess()
        {
            var root = _bunit!.Render<CascadingValue<HttpContext>>(parameters =>
                                                                   parameters
                                                                    .Add(p => p.Value, httpContext)
                                                                    .AddChildContent<Blazor.Shop.Admin.Components.Account.Pages.Register>());

            var cut = root.FindComponent<Blazor.Shop.Admin.Components.Account.Pages.Register>();

            cut.Find("input[id='Input.Email']").Change(email);
            cut.Find("input[id='Input.Password']").Change(password);
            cut.Find("input[id='Input.ConfirmPassword']").Change(password);
          

            await cut.Find("form").TriggerEventAsync("onsubmit", EventArgs.Empty);

            _regLogger.Verify(logger => logger.Log(
                                LogLevel.Information,
                                It.IsAny<EventId>(),
                                It.Is<It.IsAnyType>((state, _) =>
                                state.ToString() == "User created a new account with password."),
                                It.IsAny<Exception?>(),
                                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                                Times.Once);
        }

        [Test]
        public async Task TestRegisterUserFailure()
        {
            var root = _bunit!.Render<CascadingValue<HttpContext>>(parameters =>
                                                                   parameters
                                                                    .Add(p => p.Value, httpContext)
                                                                    .AddChildContent<Blazor.Shop.Admin.Components.Account.Pages.Register>());

            var cut = root.FindComponent<Blazor.Shop.Admin.Components.Account.Pages.Register>();

            cut.Find("input[id='Input.Email']").Change(email);
            cut.Find("input[id='Input.Password']").Change(password);
            cut.Find("input[id='Input.ConfirmPassword']").Change(password + "not equal");


            await cut.Find("form").TriggerEventAsync("onsubmit", EventArgs.Empty);

            Assert.That(cut.Find("[role='alert']").TextContent, Does.Contain("The password and confirmation password do not match."));
        }
    }
}
