using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Interfaces.PriceCalculation
{
    public interface IPriceCalculationForProduct
    {
        public static decimal CalculatePrice(EshopProduct product, List<EshopSpecificPrice> specificPrices)
        {
            decimal price = product.UnitPrice;
            var specificPrice = specificPrices.OrderBy(t => t.Price).FirstOrDefault();
            if (specificPrice != null)
            {
                price = specificPrice.Price;
            }
            return price;
        }

        public static Tuple<decimal,decimal> CalculatePricesForProduct(EshopProduct p, long shopId, long idCurrency, string idCountry, List<EshopSpecificPrice> allData)
        {
            DateTime now = DateTime.UtcNow;
            DateTime dtNoValue = DateTime.Parse("0000-00-00 00:00:00");
            var candidates = allData.Where(x =>
                        x.IdProduct == p.IdProduct &&
                        (x.IdShop == 0 ||
                         x.IdShop == shopId) &&
                        (x.IdCurrency == 0 ||
                         x.IdCurrency == idCurrency) &&
                        (x.IdCountry == 0 ||
                         x.IdCountry.ToString() == idCountry) &&
                        x.IdGroup == 0 ||
                        x.IdCustomer == 0 ||
                        (x.From == dtNoValue || x.From <= now) &&
                        (x.To == dtNoValue || x.To >= now))
                    .ToList();
            decimal normalPrice = p.UnitPrice; 
            decimal dicountedPrice = p.UnitPrice;
            var specificPrice = candidates.OrderBy(t => t.Price).FirstOrDefault();
            if (specificPrice != null)
            {
                dicountedPrice = specificPrice.Price;
            }
            return new Tuple<decimal,decimal>(normalPrice, dicountedPrice);
        }
    }
}
