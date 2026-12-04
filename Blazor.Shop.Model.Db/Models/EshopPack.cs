using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopPack
{
    public long IdProductPack { get; set; }

    public long IdProductItem { get; set; }

    public long IdProductAttributeItem { get; set; }

    public long Quantity { get; set; }
}
