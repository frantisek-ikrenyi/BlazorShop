using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMail
{
    public long IdMail { get; set; }

    public string Recipient { get; set; } = null!;

    public string Template { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public long IdLang { get; set; }

    public DateTime DateAdd { get; set; }
}
