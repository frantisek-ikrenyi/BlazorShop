using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopLog
{
    public long IdLog { get; set; }

    public short Severity { get; set; }

    public int? ErrorCode { get; set; }

    public string Message { get; set; } = null!;

    public string? ObjectType { get; set; }

    public long? ObjectId { get; set; }

    public long? IdShop { get; set; }

    public long? IdShopGroup { get; set; }

    public long? IdLang { get; set; }

    public byte InAllShops { get; set; }

    public long? IdEmployee { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime DateUpd { get; set; }
}
