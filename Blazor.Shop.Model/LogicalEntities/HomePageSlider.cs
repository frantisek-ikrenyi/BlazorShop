using System;
using System.Collections.Generic;
using System.Text;
using Blazor.Shop.Model.Db.Models;

namespace Blazor.Shop.Model.LogicalEntities
{
    public class HomePageSlider
    {
        public EshopHomePageSlider Slider { get; set; } 

        public EshopHomePageSliderShop Shop { get; set; }

        public List<HomePageSliderImage> Images { get; set; }
    }

    public class HomePageSliderImage
    {
        public EshopHomePageSliderImage Image { get; set; }

        public EshopEshopImageDatum ImageData { get; set; }

        public List<EshopHomePageSliderImageLang> Langs { get; set; }
    }
}
