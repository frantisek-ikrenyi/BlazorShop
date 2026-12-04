using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttachment
{
    public long IdAttachment { get; set; }

    public string File { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public long FileSize { get; set; }

    public string Mime { get; set; } = null!;
}
