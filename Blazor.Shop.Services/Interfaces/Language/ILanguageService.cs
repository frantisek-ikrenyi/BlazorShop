using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Interfaces.Language
{
    public interface ILanguageService
    {
        Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Language>> GetLanguages(CancellationToken cancellationToken = default);
    }
}
