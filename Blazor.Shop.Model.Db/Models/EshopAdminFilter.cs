using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAdminFilter
{
    public int Id { get; set; }

    public int Employee { get; set; }

    public int Shop { get; set; }

    public string Controller { get; set; } = null!;

    public string Action { get; set; } = null!;

    public string Filter { get; set; } = null!;

    public string FilterId { get; set; } = null!;
}
