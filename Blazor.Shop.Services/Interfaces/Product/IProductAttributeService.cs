using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;

namespace Blazor.Shop.Services.Interfaces.Product
{
    public interface IProductAttributeService
    {
        Task<ProductAttributes?> GetAsync(long id, CancellationToken ct = default);
        Task<IReadOnlyList<EshopProductAttribute>> ListAsync(int take = 200, CancellationToken ct = default);

        /// <summary>Adds a new attribute with all related rows. Returns new id.</summary>
        Task<long> CreateAsync(ProductAttributes dto, CancellationToken ct = default);

        /// <summary>Updates the attribute and replaces related rows (langs/images/combinations/shops).</summary>
        Task UpdateAsync(ProductAttributes dto, CancellationToken ct = default);
    }
}
