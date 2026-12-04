using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Language
    {
        public EshopLang Lang { get; set; }
        public EshopLangShop LangShop { get; set; }
    }
}
