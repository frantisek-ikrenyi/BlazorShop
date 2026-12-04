using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.LogicalEntities;

namespace Blazor.Shop.Services.Interfaces.Tax
{
    public interface ITaxService
    {
        Task<List<Blazor.Shop.Model.LogicalEntities.TaxRuleGroup>> GetAllTaxesAsync(CancellationToken cancellationToken = default);
    }
}
