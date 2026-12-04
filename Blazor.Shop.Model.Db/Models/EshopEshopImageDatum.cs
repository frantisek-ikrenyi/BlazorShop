using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopEshopImageDatum
{
    public long Id { get; set; }

    public long IdImage { get; set; }

    public string UniqueId { get; set;}

    public string Data { get; set; } = null!;

    public string? Path { get; set; }
}
