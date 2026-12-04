using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Manufacturer
    {
        public EshopManufacturer ManufacturerInfo { get; set; }
        public List<EshopManufacturerLang> ManufacturerLangs { get; set; }
        public List<EshopManufacturerShop> ManaufacturerShops { get; set; }
    }
}
