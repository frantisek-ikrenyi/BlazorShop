using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttribute
{
    public int IdAttribute { get; set; }

    public int IdAttributeGroup { get; set; }

    public string Color { get; set; } = null!;

    public int Position { get; set; }
}
