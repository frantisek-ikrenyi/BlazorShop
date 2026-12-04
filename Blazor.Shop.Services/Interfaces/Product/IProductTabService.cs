using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Interfaces.Product
{
    public interface IProductTabService
    {
        Task<ProductTab?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<string> CreateAsync(ProductTab productTab, CancellationToken cancellationToken = default);

        Task UpdateAsync(ProductTab productTab, CancellationToken cancellationToken = default);
    }
}
