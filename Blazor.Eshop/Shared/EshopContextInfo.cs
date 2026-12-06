using Blazor.Shop.Model.LogicalEntities;
using Microsoft.Extensions.Options;

namespace Blazor.Eshop.Shared
{
    public class EshopContextInfo
    {
        public EshopContextInfo(IOptions<ShopSettings> settings)
        {
            ShopId = settings.Value.ShopId;
        }


        /// <summary>
        /// Current shop (multi-shop support)
        /// </summary>
        public int ShopId { get; set; }

        public string GuestId { get; set; }

        public ShopContext context { get; set; }
    }
}
