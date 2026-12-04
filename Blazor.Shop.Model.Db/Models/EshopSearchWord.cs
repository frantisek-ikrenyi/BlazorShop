using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopSearchWord
{
    public long IdWord { get; set; }

    public long IdShop { get; set; }

    public long IdLang { get; set; }

    public string Word { get; set; } = null!;
}
