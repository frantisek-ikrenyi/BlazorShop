using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMemcachedServer
{
    public long IdMemcachedServer { get; set; }

    public string Ip { get; set; } = null!;

    public long Port { get; set; }

    public long Weight { get; set; }
}
