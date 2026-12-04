using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderDetail
{
    public long IdOrderDetail { get; set; }

    public long IdOrder { get; set; }

    public int? IdOrderInvoice { get; set; }

    public long? IdWarehouse { get; set; }

    public long IdShop { get; set; }

    public long ProductId { get; set; }

    public long? ProductAttributeId { get; set; }

    public long? IdCustomization { get; set; }

    public string ProductName { get; set; } = null!;

    public long ProductQuantity { get; set; }

    public int ProductQuantityInStock { get; set; }

    public long ProductQuantityRefunded { get; set; }

    public long ProductQuantityReturn { get; set; }

    public long ProductQuantityReinjected { get; set; }

    public decimal ProductPrice { get; set; }

    public decimal ReductionPercent { get; set; }

    public decimal ReductionAmount { get; set; }

    public decimal ReductionAmountTaxIncl { get; set; }

    public decimal ReductionAmountTaxExcl { get; set; }

    public decimal GroupReduction { get; set; }

    public decimal ProductQuantityDiscount { get; set; }

    public string? ProductEan13 { get; set; }

    public string? ProductIsbn { get; set; }

    public string? ProductUpc { get; set; }

    public string? ProductMpn { get; set; }

    public string? ProductReference { get; set; }

    public string? ProductSupplierReference { get; set; }

    public decimal ProductWeight { get; set; }

    public long? IdTaxRulesGroup { get; set; }

    public byte TaxComputationMethod { get; set; }

    public string TaxName { get; set; } = null!;

    public decimal TaxRate { get; set; }

    public decimal Ecotax { get; set; }

    public decimal EcotaxTaxRate { get; set; }

    public short DiscountQuantityApplied { get; set; }

    public string? DownloadHash { get; set; }

    public long? DownloadNb { get; set; }

    public DateTime? DownloadDeadline { get; set; }

    public decimal TotalPriceTaxIncl { get; set; }

    public decimal TotalPriceTaxExcl { get; set; }

    public decimal UnitPriceTaxIncl { get; set; }

    public decimal UnitPriceTaxExcl { get; set; }

    public decimal TotalShippingPriceTaxIncl { get; set; }

    public decimal TotalShippingPriceTaxExcl { get; set; }

    public decimal PurchaseSupplierPrice { get; set; }

    public decimal OriginalProductPrice { get; set; }

    public decimal OriginalWholesalePrice { get; set; }

    public decimal TotalRefundedTaxExcl { get; set; }

    public decimal TotalRefundedTaxIncl { get; set; }
}
