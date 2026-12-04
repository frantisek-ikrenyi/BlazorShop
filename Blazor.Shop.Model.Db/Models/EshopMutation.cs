using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopMutation
{
    public long IdMutation { get; set; }

    public string MutationTable { get; set; } = null!;

    public long MutationRowId { get; set; }

    public string? MutationAction { get; set; }

    public string? MutatorType { get; set; }

    public string MutatorIdentifier { get; set; } = null!;

    public string? MutationDetails { get; set; }

    public DateTime DateAdd { get; set; }
}
