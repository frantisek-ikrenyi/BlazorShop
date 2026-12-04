using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductAttributeCombination
{
    public long IdAttribute { get; set; }

    public long IdProductAttribute { get; set; }
}
