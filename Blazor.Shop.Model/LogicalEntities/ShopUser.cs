using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class ShopUser
    {
        public EshopGuest GuestUser { get; set; }
        public EshopCustomer Customer { get; set; }
        public AspNetUser LoggedUser { get; set; }
    }
}
