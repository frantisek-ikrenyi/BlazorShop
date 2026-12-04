using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Tax;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Tax
{
    public class TaxService : ITaxService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;


        public TaxService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.TaxRuleGroup>> GetAllTaxesAsync(CancellationToken cancellationToken = default)
        {
            await using var _db = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var result = new List<Blazor.Shop.Model.LogicalEntities.TaxRuleGroup>();

            var taxes = _db.EshopTaxRulesGroups.AsNoTracking().ToList();
            foreach (var taxis in taxes)
            {
                Model.LogicalEntities.TaxRuleGroup tax = new();
                tax.Group = taxis;
                tax.Rules = new List<TaxRule>();
                tax.GroupShop = new List<EshopTaxRulesGroupShop>();
                tax.GroupShop.AddRange(_db.EshopTaxRulesGroupShops.Where(t=>t.IdTaxRulesGroup == taxis.IdTaxRulesGroup).AsNoTracking());
                var dbRules = _db.EshopTaxRules.Where(t=>t.IdTaxRulesGroup == taxis.IdTaxRulesGroup).AsNoTracking().ToList();
                foreach(var dbRule in dbRules)
                {
                    TaxRule rule = new TaxRule();
                    rule.Rule = dbRule;
                    rule.TaxItem = _db.EshopTaxes.FirstOrDefault(t => t.IdTax == dbRule.IdTax);
                    rule.Langs = new List<EshopTaxLang>();
                    rule.Langs.AddRange(_db.EshopTaxLangs.Where(t => t.IdTax == dbRule.IdTax).AsNoTracking());
                    tax.Rules.Add(rule);
                }
                result.Add(tax);
            }
            return result;
        }
    }
}
