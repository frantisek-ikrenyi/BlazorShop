using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopImage
{
    public long IdImage { get; set; }

    public long IdProduct { get; set; }

    public int Position { get; set; }

    public byte? Cover { get; set; }
}
