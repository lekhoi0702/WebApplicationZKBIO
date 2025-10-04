using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccAlarmMonitor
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

    public string? AreaName { get; set; }

    public string? DevAlias { get; set; }

    public string? DevSn { get; set; }

    public string? EventName { get; set; }

    public long? EventNum { get; set; }

    public string? EventPointName { get; set; }

    public DateTime? EventTime { get; set; }

    public string? Name { get; set; }

    public string? Pin { get; set; }

    public short? Priority { get; set; }

    public string? ReaderName { get; set; }

    public short? Status { get; set; }

    public virtual ICollection<AccAlarmmonitorHistory> AccAlarmmonitorHistories { get; set; } = new List<AccAlarmmonitorHistory>();
}
