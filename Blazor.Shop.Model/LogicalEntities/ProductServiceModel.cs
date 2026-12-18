using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public sealed class ProductServiceOption
    {
        public required EshopProductService Service { get; init; }
        public required EshopProductServiceLink Link { get; init; }
        public required EshopServiceType ServiceType { get; init; }
        public ICollection<EshopProductServiceLang> Langs { get; init; } = [];
        public ICollection<EshopProductServiceShop> Shops { get; init; } = [];
        public ICollection<EshopServiceTypeLang> TypeLangs { get; init; } = [];
        public decimal PriceTaxExcl { get; init; }
        public decimal PriceTaxIncl { get; init; }

        public bool ConflictsWith(ProductServiceOption other) =>
            Link.IdProductServiceLink != other.Link.IdProductServiceLink &&
            !string.IsNullOrWhiteSpace(Link.ExclusiveGroup) &&
            string.Equals(Link.ExclusiveGroup, other.Link.ExclusiveGroup, StringComparison.OrdinalIgnoreCase);
    }

    public sealed class CartItemService
    {
        public required EshopCartProductService Info { get; init; }
        public required ProductServiceOption Service { get; init; }
        public decimal TotalPriceTaxIncl => Info.Quantity * Info.UnitPriceTaxIncl;
        public decimal TotalPriceTaxExcl => Info.Quantity * Info.UnitPriceTaxExcl;
    }

    // Compose this with the existing CartItem without requiring it to be partial.
    public sealed class CartLineServices
    {
        public required EshopCartProduct Parent { get; init; }
        public ICollection<ProductServiceOption> AvailableServices { get; init; } = [];
        public ICollection<CartItemService> Services { get; init; } = [];
        public decimal ServicesTaxIncl => Services.Sum(x => x.TotalPriceTaxIncl);
        public decimal ServicesTaxExcl => Services.Sum(x => x.TotalPriceTaxExcl);
    }

    public sealed class PurchasedService
    {
        public required EshopOrderDetailService Info { get; init; }
        public required EshopOrderDetail Parent { get; init; }
        public ICollection<EshopOrderDetailServiceTax> Taxes { get; init; } = [];
        public ICollection<ProductWarranty> Warranties { get; init; } = [];
    }

    public sealed class ProductWarranty
    {
        public required EshopProductWarranty Info { get; init; }
        public ICollection<EshopWarrantyClaim> Claims { get; init; } = [];
        public bool Covers(DateOnly day) =>
            Info.Status == WarrantyStatus.Active &&
            DateOnly.FromDateTime(Info.DateStart) <= day &&
            day <= DateOnly.FromDateTime(Info.DateEnd);
    }
}
