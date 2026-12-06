using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public sealed class Order
    {
        public required EshopOrder OrderInfo { get; init; }
        public long Id => OrderInfo.IdOrder;
        public string? Reference => OrderInfo.Reference;

        public OrderStatus? CurrentStatus { get; init; }
        public IReadOnlyList<OrderStatusChange> History { get; init; } = [];

        public IReadOnlyList<OrderLine> Lines { get; init; } = [];
        public IReadOnlyList<EshopOrderCarrier> Shipments { get; init; } = [];
        public IReadOnlyList<EshopOrderCartRule> Discounts { get; init; } = [];
        public IReadOnlyList<OrderInvoice> Invoices { get; init; } = [];
        public IReadOnlyList<EshopOrderPayment> Payments { get; init; } = [];
        public IReadOnlyList<OrderReturn> Returns { get; init; } = [];
        public IReadOnlyList<OrderCreditSlip> CreditSlips { get; init; } = [];
    }

    public sealed class OrderLine
    {
        public required EshopOrderDetail Detail { get; init; }
        public IReadOnlyList<EshopOrderDetailTax> Taxes { get; init; } = [];
    }

    public sealed class OrderInvoice
    {
        public required EshopOrderInvoice Invoice { get; init; }
        public IReadOnlyList<EshopOrderInvoiceTax> Taxes { get; init; } = [];
        public IReadOnlyList<EshopOrderInvoicePayment> PaymentLinks { get; init; } = [];
    }

    public sealed class OrderReturn
    {
        public required EshopOrderReturn ReturnInfo { get; init; }
        public EshopOrderReturnState? State { get; init; }
        public IReadOnlyList<EshopOrderReturnStateLang> Translations { get; init; } = [];
        public IReadOnlyList<EshopOrderReturnDetail> Lines { get; init; } = [];
    }

    public sealed class OrderCreditSlip
    {
        public required EshopOrderSlip Slip { get; init; }
        public IReadOnlyList<EshopOrderSlipDetail> Lines { get; init; } = [];
    }

    public sealed class OrderStatus
    {
        public required EshopOrderState State { get; init; }
        public IReadOnlyList<EshopOrderStateLang> Translations { get; init; } = [];
    }

    public sealed class OrderStatusChange
    {
        public required EshopOrderHistory Entry { get; init; }
        public OrderStatus? Status { get; init; }
    }

}
