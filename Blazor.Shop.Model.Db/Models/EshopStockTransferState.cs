using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Text;


namespace Blazor.Shop.Model.Db.Models
{
    public class EshopStockTransferState
    {
        public long IdStockTransferState { get; set; }
        public String Code { get; set; }
        public String Color { get; set; }
        public bool Editable { get; set; }
        public bool IsFinal { get; set; }
        public bool Active { get; set; }
        public int Position { get; set; }
    }
}
