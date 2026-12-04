using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.Supplier
{
    public interface ISupplierService
    {
        Task<long> InsertAsync(Blazor.Shop.Model.LogicalEntities.Supplier supplier, CancellationToken cancellationToken = default);
        Task UpdateAsync(Blazor.Shop.Model.LogicalEntities.Supplier supplier, CancellationToken cancellationToken = default);
        Task DeleteAsync(long idSupplier, CancellationToken cancellationToken = default);
        Task<Blazor.Shop.Model.LogicalEntities.Supplier?> GetByIdAsync(long idSupplier, CancellationToken cancellationToken = default);
        Task<List<Blazor.Shop.Model.LogicalEntities.Supplier>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
