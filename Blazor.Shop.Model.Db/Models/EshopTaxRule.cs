using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopTaxRule
{
    public int IdTaxRule { get; set; }

    public int IdTaxRulesGroup { get; set; }

    public int IdCountry { get; set; }

    public int IdState { get; set; }

    public string ZipcodeFrom { get; set; } = null!;

    public string ZipcodeTo { get; set; } = null!;

    public int IdTax { get; set; }

    public int Behavior { get; set; }

    public string Description { get; set; } = null!;
}
