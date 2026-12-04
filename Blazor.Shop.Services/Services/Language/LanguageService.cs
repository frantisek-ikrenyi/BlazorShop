using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Language;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Language
{
    public class LanguageService : ILanguageService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public LanguageService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Language>> GetLanguages(CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var langList = new List<Blazor.Shop.Model.LogicalEntities.Language>();

            var langs = dbContext.EshopLangs.Where(t => t.Active == 1).ToList();
            var langShops = dbContext.EshopLangShops.ToList();

            foreach (var l in langs)
            {

                Blazor.Shop.Model.LogicalEntities.Language lang = new Model.LogicalEntities.Language();
                lang.Lang = l;
                lang.LangShop = langShops.FirstOrDefault(t => t.IdLang == l.IdLang);
                langList.Add(lang);
            }

            return langList;
        }
    }
}
