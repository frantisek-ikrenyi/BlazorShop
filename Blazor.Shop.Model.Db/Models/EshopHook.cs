using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopHook
{
    public long IdHook { get; set; }

    public string Name { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public byte Active { get; set; }

    public short Position { get; set; }
}
