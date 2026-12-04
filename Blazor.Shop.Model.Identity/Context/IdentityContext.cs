using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Blazor.Shop.Model.Identity.Context
{
    public class ApplicationUser : IdentityUser
    {
    }

    public sealed class IdentityContext : IdentityDbContext<ApplicationUser>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options)
            : base(options)
        {
        }
    }
}
