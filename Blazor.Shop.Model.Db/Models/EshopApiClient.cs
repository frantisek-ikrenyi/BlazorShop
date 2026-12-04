using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopApiClient
{
    public long IdApiClient { get; set; }

    public string ClientId { get; set; } = null!;

    public string ClientName { get; set; } = null!;

    public string? ClientSecret { get; set; }

    public short Enabled { get; set; }

    public string Scopes { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ExternalIssuer { get; set; }

    public int Lifetime { get; set; }
}
