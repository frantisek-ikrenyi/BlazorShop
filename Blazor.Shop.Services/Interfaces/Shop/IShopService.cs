using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.Shop
{
    public interface IShopService
    {
        Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Shop>> GetShops(CancellationToken cancellationToken = default);
    }
}
