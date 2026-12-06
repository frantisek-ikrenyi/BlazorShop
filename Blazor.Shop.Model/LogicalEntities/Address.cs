using Blazor.Shop.Model.Db.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class Address
    {
        public EshopAddress AddressDetail { get; set; }
        public EshopAddressFormat Format { get; set; }
    }
}
