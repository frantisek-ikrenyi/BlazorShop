using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Carrier
    {
        public byte Active { get; set; }
        public byte Deleted { get; set; }
        public string? ExternalModuleName { get; set; }
        public int? Grade { get; set; }
        public long IdCarrier { get; set; }
        public long IdReference { get; set; }
        public byte IsFree { get; set; }
        public byte IsModule { get; set; }
        public int? MaxDepth { get; set; }
        public int? MaxHeight { get; set; }
        public decimal? MaxWeight { get; set; }
        public int? MaxWidth { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte NeedRange { get; set; }
        public long Position { get; set; }
        public byte RangeBehavior { get; set; }
        public byte ShippingExternal { get; set; }
        public byte ShippingHandling { get; set; }
        public int ShippingMethod { get; set; }
        public string? Url { get; set; }
    }

    public class CarrierGroup
    {
        public long IdCarrier { get; set; }
        public long IdGroup { get; set; }
    }

    public class CarrierLang
    {
        public string? Delay { get; set; }
        public long IdCarrier { get; set; }
        public long IdLang { get; set; }
        public long IdShop { get; set; }
    }

    public class CarrierShop
    {
        public long IdCarrier { get; set; }
        public long IdShop { get; set; }
    }

    public class CarrierTaxRulesGroupShop
    {
        public long IdCarrier { get; set; }
        public long IdShop { get; set; }
        public long IdTaxRulesGroup { get; set; }
    }

    public class CarrierZone
    {
        public long IdCarrier { get; set; }
        public long IdZone { get; set; }
    }

    public class CartRuleCarrier
    {
        public long IdCarrier { get; set; }
        public long IdCartRule { get; set; }
    }

    public class ModuleCarrier
    {
        public long IdModule { get; set; }
        public int IdReference { get; set; }
        public long IdShop { get; set; }
    }

    public class OrderCarrier
    {
        public DateTime DateAdd { get; set; }
        public long IdCarrier { get; set; }
        public long IdOrder { get; set; }
        public int IdOrderCarrier { get; set; }
        public long? IdOrderInvoice { get; set; }
        public decimal? ShippingCostTaxExcl { get; set; }
        public decimal? ShippingCostTaxIncl { get; set; }
        public string? TrackingNumber { get; set; }
        public decimal? Weight { get; set; }
    }

    public class ProductCarrier
    {
        public long IdCarrierReference { get; set; }
        public long IdProduct { get; set; }
        public long IdShop { get; set; }
    }

    public class WarehouseCarrier
    {
        public long IdCarrier { get; set; }
        public long IdWarehouse { get; set; }
    }
}
