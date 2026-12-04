using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopDateRange
{
    public long IdDateRange { get; set; }

    public DateTime TimeStart { get; set; }

    public DateTime TimeEnd { get; set; }
}
