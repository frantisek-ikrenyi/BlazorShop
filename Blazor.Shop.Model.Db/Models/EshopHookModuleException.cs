using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopHookModuleException
{
    public long IdHookModuleExceptions { get; set; }

    public long IdShop { get; set; }

    public long IdModule { get; set; }

    public long IdHook { get; set; }

    public string? FileName { get; set; }
}
