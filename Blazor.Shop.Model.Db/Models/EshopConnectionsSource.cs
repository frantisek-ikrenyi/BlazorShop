using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConnectionsSource
{
    public long IdConnectionsSource { get; set; }

    public long IdConnections { get; set; }

    public string? HttpReferer { get; set; }

    public string? RequestUri { get; set; }

    public string? Keywords { get; set; }

    public DateTime DateAdd { get; set; }
}
