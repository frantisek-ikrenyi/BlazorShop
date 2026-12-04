using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopHomePageSliderImage
    {
        public long Id { get; set; }

        public long IdImage { get; set; }

        public short Order { get; set; }

        public int IdSlider { get; set; }
    }
}
