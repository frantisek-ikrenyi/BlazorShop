using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class CartRule
    {
        public EshopCartRule Rule { get; set; }

        public ICollection<EshopCartRuleLang> Langs { get; set; } = new List<EshopCartRuleLang>();
        public ICollection<EshopCartRuleShop> Shops { get; set; } = new List<EshopCartRuleShop>();
        public ICollection<EshopCartRuleCombination> Combinations { get; set; } = new List<EshopCartRuleCombination>();
        public ICollection<EshopCartRuleProductRuleGroup> ProductRuleGroups { get; set; } = new List<EshopCartRuleProductRuleGroup>();
    }
}
