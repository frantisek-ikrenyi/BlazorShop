using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Supplier
    {
        public EshopSupplier SupplierInfo { get; set; }
        public List<EshopSupplierLang> SupplierLangs { get; set; }
        public List<EshopSupplierShop> SupplierShop { get; set; }

    }
}
