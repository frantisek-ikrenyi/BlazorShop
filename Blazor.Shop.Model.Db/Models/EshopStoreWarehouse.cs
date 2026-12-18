using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStoreWarehouse
    {
        public long IdStoreWareHouse {  get; set; }
        public long IdStore { get; set; }
        public long IdWarehouse { get; set; }
        public bool IsDefault { get; set; }
        public bool AllowPickup { get; set; }
        public bool AllowShipping { get; set; }
        public bool AllowPosSale  { get; set; }
        public bool Active { get; set; }
        public DateTime DateAdd { get; set; }
        public DateTime DateUpd { get; set; }
    }
}
