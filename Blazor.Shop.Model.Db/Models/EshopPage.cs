using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopPage
{
    public long IdPage { get; set; }

    public long IdPageType { get; set; }

    public long? IdObject { get; set; }
}
