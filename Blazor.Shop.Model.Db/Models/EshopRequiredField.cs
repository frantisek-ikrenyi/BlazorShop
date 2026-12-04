using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopRequiredField
{
    public int IdRequiredField { get; set; }

    public string ObjectName { get; set; } = null!;

    public string FieldName { get; set; } = null!;
}
