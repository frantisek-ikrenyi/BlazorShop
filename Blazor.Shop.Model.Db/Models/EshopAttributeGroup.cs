using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttributeGroup
{
    public int IdAttributeGroup { get; set; }

    public short IsColorGroup { get; set; }

    public string GroupType { get; set; } = null!;

    public int Position { get; set; }
}
