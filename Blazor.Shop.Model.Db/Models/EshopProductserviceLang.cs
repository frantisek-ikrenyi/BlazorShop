using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EshopProductServiceLang
    {
        public long IdProductService { get; set; }

        public long IdLang { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public string? DescriptionShort { get; set; }

        public string? Terms { get; set; }

        public virtual EshopProductService ProductService
        { get; set; } = null!;
    }
}
