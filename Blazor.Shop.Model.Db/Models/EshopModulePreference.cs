using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopModulePreference
{
    public int IdModulePreference { get; set; }

    public int IdEmployee { get; set; }

    public string Module { get; set; } = null!;

    public short? Interest { get; set; }

    public short? Favorite { get; set; }
}
