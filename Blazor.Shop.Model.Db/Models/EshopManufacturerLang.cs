using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopManufacturerLang
{
    public long IdManufacturer { get; set; }

    public long IdLang { get; set; }

    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }
}
