using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Product
    {
        public EshopProduct EshopProduct { get; set; }
        public List<EshopProductLang> eshopProductLangs { get; set; }
        public List<EshopProductAttachment> eshopProductAttachments { get; set; }
        public List<ProductImage> eshopImages { get; set; }
        public List<EshopProductShop> eshopProductShops { get; set; }
        public List<EshopProductSupplier> eshopProductSuppliers { get; set; }
        public List<EshopProductTag> eshopProductTags { get; set; }
        public List<EshopProductSale> eshopProductSale { get; set; }
        public List<EshopProductCarrier> eshopProductCarrier { get; set; }
        public List<EshopProductCountryTax> eshopProductCountryTax { get; set; }
        public List<EshopProductDownload> eshopProductDownload { get; set; }
        public List<EshopProductGroupReductionCache> eshopProductGroupReductionCache { get; set; }
        public List<ProductAttributes> eshopProductAttributes { get; set; }

        public List<ProductTab> productTabs { get; set; }
        public bool Edited { get; set; }

        public decimal ShopPrice { get; set; }
    }

    public class ProductTab
    {
        public EShopProductTab? productTab { get; set; }

        public List<EShopProductTabLang> productTabLangs { get; set; }
    }
}
