using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccPersonlimit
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

    public string? Remark { get; set; }

    public DateTime? ValidDate { get; set; }

    public int? ValidDays { get; set; }

    public int? ValidTimes { get; set; }

    public short ValidType { get; set; }

    public virtual ICollection<AccPersonPersonlimit> AccPersonPersonlimits { get; set; } = new List<AccPersonPersonlimit>();

    public virtual ICollection<AccPersonlimitZone> AccPersonlimitZones { get; set; } = new List<AccPersonlimitZone>();
}
