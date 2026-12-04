using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCmsCategory
{
    public long IdCmsCategory { get; set; }

    public long IdParent { get; set; }

    public byte LevelDepth { get; set; }

    public byte Active { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }

    public long Position { get; set; }
}
