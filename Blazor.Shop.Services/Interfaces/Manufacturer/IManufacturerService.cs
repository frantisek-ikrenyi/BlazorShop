using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.Manufacturer
{
    public interface IManufacturerService
    {
        Task<long> InsertAsync(Blazor.Shop.Model.LogicalEntities.Manufacturer manufacturer, CancellationToken cancellationToken = default);
        Task UpdateAsync(Blazor.Shop.Model.LogicalEntities.Manufacturer manufacturer, CancellationToken cancellationToken = default);
        Task DeleteAsync(long idManufacturer, CancellationToken cancellationToken = default);
        Task<Blazor.Shop.Model.LogicalEntities.Manufacturer?> GetByIdAsync(long idManufacturer, CancellationToken cancellationToken = default);
        Task<List<Blazor.Shop.Model.LogicalEntities.Manufacturer>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
