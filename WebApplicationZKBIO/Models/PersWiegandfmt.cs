using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersWiegandfmt
{
    public string Id { get; set; } = null!;

    public string? AppId { get; set; }

    public string? BioTblId { get; set; }

    public string? CompanyId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? CreaterCode { get; set; }

    public string? CreaterId { get; set; }

    public string? CreaterName { get; set; }

    public int? OpVersion { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? UpdaterCode { get; set; }

    public string? UpdaterId { get; set; }

    public string? UpdaterName { get; set; }

    public long? BusinessId { get; set; }

    public string? CardFmt { get; set; }

    public bool? InitFlag { get; set; }

    public bool? IsDefaultFmt { get; set; }

    public string Name { get; set; } = null!;

    public string? ParityFmt { get; set; }

    public string? SiteCode { get; set; }

    public short WiegandCount { get; set; }

    public short? WiegandMode { get; set; }
}
