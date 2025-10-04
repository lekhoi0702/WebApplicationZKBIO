using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccDstime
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

    public long? BussinessId { get; set; }

    public short DstimeMode { get; set; }

    public string EndTime { get; set; } = null!;

    public string? EndYear { get; set; }

    public bool? InitFlag { get; set; }

    public string Name { get; set; } = null!;

    public string StartTime { get; set; } = null!;

    public string? StartYear { get; set; }

    public string? TimeZone { get; set; }

    public virtual ICollection<AccDevice> AccDevices { get; set; } = new List<AccDevice>();
}
