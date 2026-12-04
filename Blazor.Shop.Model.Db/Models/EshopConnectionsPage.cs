using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConnectionsPage
{
    public long IdConnections { get; set; }

    public long IdPage { get; set; }

    public DateTime TimeStart { get; set; }

    public DateTime? TimeEnd { get; set; }
}
