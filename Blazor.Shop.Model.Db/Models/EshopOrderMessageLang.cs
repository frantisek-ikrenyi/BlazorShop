using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopOrderMessageLang
{
    public long IdOrderMessage { get; set; }

    public long IdLang { get; set; }

    public string Name { get; set; } = null!;

    public string Message { get; set; } = null!;
}
