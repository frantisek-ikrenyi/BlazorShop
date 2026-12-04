using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCm
{
    public long IdCms { get; set; }

    public long IdCmsCategory { get; set; }

    public long Position { get; set; }

    public byte Active { get; set; }

    public byte Indexation { get; set; }
}
