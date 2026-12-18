using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopProductServicePriceRange
    {
        public long IdProductServicePriceRange { get; set; }

        public long IdProductService { get; set; }

        public long IdShop { get; set; }

        public long IdCurrency { get; set; }

        public decimal PriceFrom { get; set; }

        public decimal? PriceTo { get; set; }

        public decimal ServicePrice { get; set; }

        public bool Active { get; set; } = true;

        public DateTime DateAdd { get; set; }

        public DateTime DateUpd { get; set; }

        public virtual EshopProductServiceShop ProductServiceShop
        { get; set; } = null!;

        public virtual EshopCurrency Currency
        { get; set; } = null!;
    }
}
