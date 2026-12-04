using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class TaxRule
    {
        public EshopTax TaxItem { get; set; }
        public List<EshopTaxLang> Langs {get;set;}
        public EshopTaxRule Rule { get; set; }
    }

    public class TaxRuleGroup
    {
        public EshopTaxRulesGroup Group { get; set; }

        public List<TaxRule> Rules { get; set; }

        public List<EshopTaxRulesGroupShop> GroupShop { get; set; }
    }

}
