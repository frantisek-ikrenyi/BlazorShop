using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Category
    {
        public EshopCategory CategoryInfo { get; set; }
        public List<EshopCategoryGroup> GroupInfos { get; set; }
        public List<EshopCategoryLang> CategoryLangs { get; set; }
        public List<EshopCategoryShop> CategoryShops { get; set; }

        public bool Edited { get; set; }
        
        public EshopCategoryLang CurrentLang { get; set; }
        public EshopCategoryShop CurrentShop { get; set; }
    }
}
