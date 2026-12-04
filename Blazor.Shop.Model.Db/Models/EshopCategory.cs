using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCategory
{
    public long IdCategory { get; set; }

    public long IdParent { get; set; }

    public long IdShopDefault { get; set; }

    public byte LevelDepth { get; set; }

    public long Nleft { get; set; }

    public long Nright { get; set; }

    public byte Active { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public string RedirectType { get; set; } = null!;

    public long IdTypeRedirected { get; set; }

    public long Position { get; set; }

    public short IsRootCategory { get; set; }
}
