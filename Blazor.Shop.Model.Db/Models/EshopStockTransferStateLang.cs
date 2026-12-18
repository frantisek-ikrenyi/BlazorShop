using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;


namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferStateLang
    {
        public long IdStockTransferState { get; set; }
        public long IdLang { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
    }
}
