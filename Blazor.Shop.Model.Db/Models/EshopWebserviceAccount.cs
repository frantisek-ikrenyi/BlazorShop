using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopWebserviceAccount
{
    public int IdWebserviceAccount { get; set; }

    public string Key { get; set; } = null!;

    public string? Description { get; set; }

    public string ClassName { get; set; } = null!;

    public short IsModule { get; set; }

    public string? ModuleName { get; set; }

    public short Active { get; set; }
}
