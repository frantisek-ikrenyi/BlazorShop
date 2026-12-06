using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Customer
    {
        public EshopCustomer CustomerItem { get; set; }

        public List<CustomerGroup> CustomerGroups { get; set; }

        public List<CustomerThread> Threads { get; set; }

        public List<CustomerSession> Sessions { get; set; }
        
    }

    public class CustomerGroup
    {
        public EshopCustomerGroup Group { get; set; }  
    }

    public class CustomerMessage
    {
        public EshopCustomerMessage Message { get; set; }
    }


    public class CustomerSession
    {
        public EshopCustomerSession Session { get; set; }
    }

    public class CustomerThread
    {
        public EshopCustomerThread Thread { get; set; } 
        public List<CustomerMessage> Messages { get; set; }
    }
}
