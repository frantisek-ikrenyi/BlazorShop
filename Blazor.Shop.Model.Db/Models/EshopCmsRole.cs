using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCmsRole
{
    public long IdCmsRole { get; set; }

    public string Name { get; set; } = null!;

    public long IdCms { get; set; }
}
