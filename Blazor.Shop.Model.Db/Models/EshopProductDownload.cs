using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public partial class EshopProductDownload
{
    public long IdProductDownload { get; set; }

    public long IdProduct { get; set; }

    public string? DisplayFilename { get; set; }

    public string? Filename { get; set; }

    public DateTime DateAdd { get; set; }

    public DateTime? DateExpiration { get; set; }

    public long? NbDaysAccessible { get; set; }

    public long? NbDownloadable { get; set; }

    public byte Active { get; set; }

    public byte IsShareable { get; set; }
}
