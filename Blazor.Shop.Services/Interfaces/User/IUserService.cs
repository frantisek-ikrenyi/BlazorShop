using Blazor.Shop.Model.Db.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.User
{
    public interface IUserService
    {
        Task<IdentityResult> CreateUserAsync(
            string email,
            string password,
            int shopId,
            string? fullName = null,
            CancellationToken cancellationToken = default);
    }
}
