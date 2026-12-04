using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class ShopContext
    {
       
        /// <summary>
        /// Current logged user
        /// </summary>
        public ShopUser? User { get; set; }

        /// <summary>
        /// Current language (en, sk, cs...)
        /// </summary>
        public string Language { get; set; } = "en";

        /// <summary>
        /// Current currency (EUR, USD...)
        /// </summary>
        public string Currency { get; set; } = "EUR";

        /// <summary>
        /// Optional session identifier
        /// </summary>
        public Guid SessionId { get; set; }

        public Cart CurrentCart { get; set; }
        public bool IsAuthenticated => User?.LoggedUser != null;

        public void Logout()
        {
            User.LoggedUser = null;
        }
    }
}
