using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopCustomizationField
{
    public long IdCustomizationField { get; set; }

    public long IdProduct { get; set; }

    public short Type { get; set; }

    public short Required { get; set; }

    public short IsModule { get; set; }

    public short IsDeleted { get; set; }
}
