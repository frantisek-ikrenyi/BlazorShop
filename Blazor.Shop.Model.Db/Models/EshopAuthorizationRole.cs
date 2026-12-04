using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAuthorizationRole
{
    public long IdAuthorizationRole { get; set; }

    public string Slug { get; set; } = null!;
}
