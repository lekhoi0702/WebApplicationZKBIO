using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccTriggergroup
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

    public short? Type { get; set; }

    public virtual ICollection<AccAntipassback> AccAntipassbackTriggerGroup1Navigations { get; set; } = new List<AccAntipassback>();

    public virtual ICollection<AccAntipassback> AccAntipassbackTriggerGroup2Navigations { get; set; } = new List<AccAntipassback>();

    public virtual ICollection<AccInterlock> AccInterlockTriggerGroup1Navigations { get; set; } = new List<AccInterlock>();

    public virtual ICollection<AccInterlock> AccInterlockTriggerGroup2Navigations { get; set; } = new List<AccInterlock>();

    public virtual ICollection<AccTriggergroupAddr> AccTriggergroupAddrs { get; set; } = new List<AccTriggergroupAddr>();
}
