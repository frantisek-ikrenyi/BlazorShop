using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopFeatureFlag
{
    public long IdFeatureFlag { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public short State { get; set; }

    public string LabelWording { get; set; } = null!;

    public string LabelDomain { get; set; } = null!;

    public string DescriptionWording { get; set; } = null!;

    public string DescriptionDomain { get; set; } = null!;

    public string Stability { get; set; } = null!;
}
