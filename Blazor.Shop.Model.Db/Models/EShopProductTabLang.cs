using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Model.Db.Models
{
    public partial class EShopProductTabLang
    {
        public string Id { get; set; }

        public string TabId { get; set; }

        public long LangId { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }
    }
}
