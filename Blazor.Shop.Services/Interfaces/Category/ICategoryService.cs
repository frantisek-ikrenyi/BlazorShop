using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.Category
{
    public interface ICategoryService
    {
        Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Category>> GetCategories(CancellationToken cancellationToken = default);

        Task<Model.LogicalEntities.Category> GetCategory(long id, CancellationToken cancellationToken = default);

        Task<bool> AddCategory(Model.LogicalEntities.Category category, CancellationToken cancellationToken = default);

        Task<bool> SaveCategory(Model.LogicalEntities.Category category, CancellationToken cancellationToken = default);

        Task<bool> DeleteCategory(long id, CancellationToken cancellationToken = default);

        Task<Model.LogicalEntities.Category> GetEmptyCategory(CancellationToken cancellationToken = default);

        Task<Model.LogicalEntities.Category> GetEmptyRootCategory(CancellationToken cancellationToken = default);
     }
}
