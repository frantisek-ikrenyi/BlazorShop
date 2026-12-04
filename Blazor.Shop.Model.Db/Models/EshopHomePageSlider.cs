using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopHomePageSlider
    {
        public int Id { get; set; }

        public bool Active { get; set;}

        public string Hook { get; set; }

        public bool LazyLoad { get; set; }
    }
}
