using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopHomePageSliderImageLang
    {
        public long Id { get; set; }
        public long IdImage { get; set; }

        public int IdLang { get; set; }

        public string Title { get; set; }

        public string Link { get; set; }
    }
}
