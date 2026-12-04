using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.LogicalEntities;

namespace Blazor.Shop.Services.Interfaces.Group
{
    public interface IGroupService
    {
        Task<List<Blazor.Shop.Model.LogicalEntities.Group>> GetAllGroups(CancellationToken cancellationToken = default);
    }
}
