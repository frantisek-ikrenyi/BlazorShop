using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;

namespace Blazor.Shop.Services.Interfaces.Product
{
    public interface IProductService
    {
        Task<List<Blazor.Shop.Model.LogicalEntities.Product>> GetProductsForCategory(long categoryId, long shopId, CancellationToken ct);
        Task<List<Blazor.Shop.Model.LogicalEntities.Product>> GetAllProducts(long shopId, CancellationToken ct);
        Task<Blazor.Shop.Model.LogicalEntities.Product?> GetProductAsync(long id, long shopId, CancellationToken ct);
        Task<long> CreateAsync(Blazor.Shop.Model.LogicalEntities.Product aggregate, CancellationToken ct);
        Task<bool> UpdateAsync(Blazor.Shop.Model.LogicalEntities.Product aggregate, CancellationToken ct);
        Task<bool> DeleteAsync(long id, CancellationToken ct);

        // NEW — language CRUD on EshopProductLang
        Task<EshopProductLang?> GetLanguageAsync(long productId, long langId, long shopId, CancellationToken ct);
        Task<bool> CreateLanguageAsync(EshopProductLang row, CancellationToken ct);     // IdProduct must be set
        Task<bool> UpdateLanguageAsync(EshopProductLang row, CancellationToken ct);     // IdProduct/IdLang/IdShop identify the row
        Task<bool> DeleteLanguageAsync(long productId, long langId, long shopId, CancellationToken ct);

    }
}
