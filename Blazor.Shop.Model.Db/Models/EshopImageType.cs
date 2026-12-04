using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopImageType
{
    public long IdImageType { get; set; }

    public string Name { get; set; } = null!;

    public long Width { get; set; }

    public long Height { get; set; }

    public short Products { get; set; }

    public short Categories { get; set; }

    public short Manufacturers { get; set; }

    public short Suppliers { get; set; }

    public short Stores { get; set; }

    public string? ThemeName { get; set; }
}
