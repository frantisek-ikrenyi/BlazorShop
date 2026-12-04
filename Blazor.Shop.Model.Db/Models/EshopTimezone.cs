using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTimezone
{
    public long IdTimezone { get; set; }

    public string Name { get; set; } = null!;
}
