using Azure.Identity;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity.Context;
using Blazor.Shop.Services.Interfaces.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.User
{


    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        private readonly IDbContextFactory<IdentityContext> _identityFactory;

        public UserService(UserManager<ApplicationUser> userManager, IDbContextFactory<EshopContext> contextFactory, IDbContextFactory<IdentityContext> identityFactory)
        {
            _userManager = userManager;
            _contextFactory = contextFactory;
            _identityFactory = identityFactory;
        }

        public async Task<IdentityResult> CreateUserAsync(
            string email,
            string password,
            int shopId,
            string? fullName = null,
            CancellationToken cancellationToken = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
            await using var _ident = await _identityFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "DuplicateEmail",
                        Description = $"User with email '{email}' already exists."
                    });
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            try
            {
                var result = await _userManager.CreateAsync(user, password);

                if (result != null && result.Succeeded)
                {
                    EshopCustomer customer = new EshopCustomer();
                    customer.Active = 1;
                    customer.Email = email;
                    customer.AspNetUserId = _ident.Users.FirstOrDefault(t => t.UserName == email).Id;
                    customer.DateAdd = DateTime.Now;
                    customer.IsGuest = 0;
                    customer.IdShop = shopId;
                    _db.EshopCustomers.Add(customer);
                }
                return result;
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(
                                        new IdentityError
                                        {
                                            Code = ex.Message,
                                            Description = ex.InnerException.ToString()
                                        });
            }
        }
    }
}
