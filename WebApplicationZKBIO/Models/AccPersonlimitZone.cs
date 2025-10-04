using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccPersonlimitZone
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

    public string Name { get; set; } = null!;

    public string? ValidDateTime { get; set; }

    public short? ValidType { get; set; }

    public string? RuleId { get; set; }

    public string? ZoneId { get; set; }

    public virtual AccPersonlimit? Rule { get; set; }

    public virtual AccZone? Zone { get; set; }
}
