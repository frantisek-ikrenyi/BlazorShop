using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EShopProductTab
    {
        public string Id { get; set; }

        public long? IdProduct { get; set; }

        public long? IdCategory { get; set; }

        public string Name { get; set; } 

        public int Position { get; set; }
    }
}
