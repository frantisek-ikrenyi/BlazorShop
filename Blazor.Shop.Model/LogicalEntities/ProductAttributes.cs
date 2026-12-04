using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazor.Shop.Model.Db.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class ProductAttributes
    {
        public EshopProductAttribute Attribute { get; set; }
        public List<EshopProductAttributeCombination> EshopProductAttributeCombinations { get; set; }

        public List<EshopProductAttributeImage> EshopProductAttributeImage { get; set; }

        public List<EshopProductAttributeLang> EshopProductAttributeLang { get; set; }
        public List<EshopProductAttributeShop> EshopProductAttributeShop { get; set; }

      public static ProductAttributes FromEntity(
       EshopProductAttribute e,
       IEnumerable<EshopProductAttributeLang> langs,
       IEnumerable<EshopProductAttributeImage> imgs,
       IEnumerable<EshopProductAttributeCombination> combs,
       IEnumerable<EshopProductAttributeShop> shops)
       {
            ProductAttributes productAttribute = new ProductAttributes();
           productAttribute.Attribute.IdProductAttribute = e.IdProductAttribute;
           productAttribute.Attribute.IdProduct = e.IdProduct;
           productAttribute.Attribute.Reference = e.Reference;
           productAttribute.Attribute.SupplierReference = e.SupplierReference;
           productAttribute.Attribute.Ean13 = e.Ean13;
           productAttribute.Attribute.Isbn = e.Isbn;
           productAttribute.Attribute.Upc = e.Upc;
           productAttribute.Attribute.Mpn = e.Mpn;
           productAttribute.Attribute.WholesalePrice = e.WholesalePrice;
           productAttribute.Attribute.Price = e.Price;
           productAttribute.Attribute.Ecotax = e.Ecotax;
           productAttribute.Attribute.Weight = e.Weight;
           productAttribute.Attribute.UnitPriceImpact = e.UnitPriceImpact;
           productAttribute.Attribute.DefaultOn = e.DefaultOn;
           productAttribute.Attribute.MinimalQuantity = e.MinimalQuantity;
           productAttribute.Attribute.LowStockThreshold = e.LowStockThreshold;
           productAttribute.Attribute.LowStockAlert = e.LowStockAlert;
           productAttribute.Attribute.AvailableDate = e.AvailableDate;
           productAttribute.EshopProductAttributeLang = langs.ToList();
           productAttribute.EshopProductAttributeImage = imgs.ToList();
           productAttribute.EshopProductAttributeCombinations = combs.ToList();
           productAttribute.EshopProductAttributeShop = shops.ToList();
           return productAttribute;
       }

        public void ApplyTo(EshopProductAttribute e)
        {
            e.IdProduct = Attribute.IdProduct;
            e.Reference = Attribute.Reference;
            e.SupplierReference = Attribute.SupplierReference;
            e.Ean13 = Attribute.Ean13;
            e.Isbn = Attribute.Isbn;
            e.Upc = Attribute.Upc;
            e.Mpn = Attribute.Mpn;
            e.WholesalePrice = Attribute.WholesalePrice;
            e.Price = Attribute.Price;
            e.Ecotax = Attribute.Ecotax;
            e.Weight = Attribute.Weight;
            e.UnitPriceImpact = Attribute.UnitPriceImpact;
            e.DefaultOn = Attribute.DefaultOn;
            e.MinimalQuantity = Attribute.MinimalQuantity;
            e.LowStockThreshold = Attribute.LowStockThreshold;
            e.LowStockAlert = Attribute.LowStockAlert;
            e.AvailableDate = Attribute.AvailableDate;
        }

        public EshopProductAttribute ToEntity()
            => new()
            {
                IdProductAttribute = this.Attribute.IdProductAttribute,
                IdProduct = this.Attribute.IdProduct,
                Reference = this.Attribute.Reference,
                SupplierReference = this.Attribute.SupplierReference,
                Ean13 = this.Attribute.Ean13,
                Isbn = this.Attribute.Isbn,
                Upc = this.Attribute.Upc,
                Mpn = this.Attribute.Mpn,
                WholesalePrice = this.Attribute.WholesalePrice,
                Price = this.Attribute.Price,
                Ecotax = this.Attribute.Ecotax,
                Weight = this.Attribute.Weight,
                UnitPriceImpact = this.Attribute.UnitPriceImpact,
                DefaultOn = this.Attribute.DefaultOn,
                MinimalQuantity = this.Attribute.MinimalQuantity,
                LowStockThreshold = this.Attribute.LowStockThreshold,
                LowStockAlert = this.Attribute.LowStockAlert,
                AvailableDate = this.Attribute.AvailableDate
            };
    }
}
