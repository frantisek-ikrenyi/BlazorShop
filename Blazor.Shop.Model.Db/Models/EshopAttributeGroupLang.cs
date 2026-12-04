using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttributeGroupLang
{
    public int IdAttributeGroup { get; set; }

    public int IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string PublicName { get; set; } = null!;
}
