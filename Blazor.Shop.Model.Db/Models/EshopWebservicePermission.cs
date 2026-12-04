using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopWebservicePermission
{
    public int IdWebservicePermission { get; set; }

    public string Resource { get; set; } = null!;

    public string Method { get; set; } = null!;

    public int IdWebserviceAccount { get; set; }
}
