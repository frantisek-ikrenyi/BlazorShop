using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConfigurationLang
{
    public long IdConfiguration { get; set; }

    public long IdLang { get; set; }

    public string? Value { get; set; }

    public DateTime? DateUpd { get; set; }
}
