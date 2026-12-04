using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopEmployeeSession
{
    public long IdEmployeeSession { get; set; }

    public long? IdEmployee { get; set; }

    public string? Token { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
