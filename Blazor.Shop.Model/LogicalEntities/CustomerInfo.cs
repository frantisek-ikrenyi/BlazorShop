using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class OrderedProduct
    {
        public Order OrderItem { get; set; }
        public Product ProductItem { get; set; }

        public DateTime Date { get; set; }
        public int Number { get; set; }
    }

    public class CustomerInfo
    {
        public Customer Data { get; set; }
        public List<Cart> Carts { get; set; }
        public List<Order> Orders { get; set; }

        public List<OrderedProduct> OrderedProducts { get; set; }

        public List<Address> Addresses { get; set; }
    }
}
