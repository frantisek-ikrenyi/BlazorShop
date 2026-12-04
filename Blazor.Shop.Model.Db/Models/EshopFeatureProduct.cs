using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopFeatureProduct
{
    public long IdFeature { get; set; }

    public long IdProduct { get; set; }

    public long IdFeatureValue { get; set; }
}
