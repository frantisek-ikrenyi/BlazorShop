using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class ProductImage
    {
        public EshopEshopImageDatum eshopEshopImage { get; set; }

        public EshopImage eshopImage { get; set; }
    }
}
