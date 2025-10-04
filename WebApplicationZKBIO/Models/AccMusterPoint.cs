using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccMusterPoint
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

    public bool Activated { get; set; }

    public DateTime? ActivatedTime { get; set; }

    public string? EmailRecipients { get; set; }

    public string? IntervalTime { get; set; }

    public bool? MessageNotification { get; set; }

    public string? MessageNotificationType { get; set; }

    public string Name { get; set; } = null!;

    public string? Remark { get; set; }

    public bool? SendReport { get; set; }

    public bool? StatisticsVisitors { get; set; }

    public virtual ICollection<AccMusterpointDept> AccMusterpointDepts { get; set; } = new List<AccMusterpointDept>();

    public virtual ICollection<AccMusterpointSignpoint> AccMusterpointSignpoints { get; set; } = new List<AccMusterpointSignpoint>();
}
