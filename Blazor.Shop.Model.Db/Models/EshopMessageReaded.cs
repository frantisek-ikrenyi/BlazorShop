using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMessageReaded
{
    public long IdMessage { get; set; }

    public long IdEmployee { get; set; }

    public DateTime DateAdd { get; set; }
}
