using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Group;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Group
{
    public class GroupService : IGroupService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public GroupService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.Group>> GetAllGroups(CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var groups = new List<Blazor.Shop.Model.LogicalEntities.Group>();
          
            var grps = dbContext.EshopGroups.ToList();
            var grpLangs = dbContext.EshopGroupLangs.ToList();


            foreach (var g in grps)
            {

                Blazor.Shop.Model.LogicalEntities.Group group = new Model.LogicalEntities.Group();
                group.EshopGroup = g;
                group.EshopGroupLangs = grpLangs.Where(t=>t.IdGroup == g.IdGroup).ToList(); 
                groups.Add(group);
            }
            
            return groups;
        }
    }
}
