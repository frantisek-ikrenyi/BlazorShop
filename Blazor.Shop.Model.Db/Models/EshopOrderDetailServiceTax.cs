using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopOrderDetailServiceTax
    {
        public long IdOrderDetailService { get; set; }
        public long IdTax { get; set; }
        public decimal Rate { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal UnitAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int Position { get; set; }
        public virtual EshopOrderDetailService OrderDetailService { get; set; } = null!;
        public virtual EshopTax Tax { get; set; } = null!;
    }
}
