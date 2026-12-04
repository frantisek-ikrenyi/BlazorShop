using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopContact
{
    public long IdContact { get; set; }

    public string Email { get; set; } = null!;

    public short CustomerService { get; set; }

    public byte Position { get; set; }
}
