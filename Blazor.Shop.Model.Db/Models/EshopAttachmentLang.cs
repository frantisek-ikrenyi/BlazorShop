using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopAttachmentLang
{
    public long IdAttachment { get; set; }

    public long IdLang { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
