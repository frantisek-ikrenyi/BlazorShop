using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopModuleHistory
{
    public int Id { get; set; }

    public int IdEmployee { get; set; }

    public int IdModule { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
