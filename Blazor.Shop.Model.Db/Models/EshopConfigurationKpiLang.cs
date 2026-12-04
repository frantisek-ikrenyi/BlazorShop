using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopConfigurationKpiLang
{
    public long IdConfigurationKpi { get; set; }

    public long IdLang { get; set; }

    public string? Value { get; set; }

    public DateTime? DateUpd { get; set; }
}
