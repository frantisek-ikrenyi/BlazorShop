using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopFeatureValue
{
    public long IdFeatureValue { get; set; }

    public long IdFeature { get; set; }

    public byte? Custom { get; set; }

    public long Position { get; set; }
}
