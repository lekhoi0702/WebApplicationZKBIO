using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccLinkageInout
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

    public short ActionTime { get; set; }

    public short ActionType { get; set; }

    public string InputId { get; set; } = null!;

    public string InputType { get; set; } = null!;

    public string? OutputId { get; set; }

    public string? OutputType { get; set; }

    public string? LinkageId { get; set; }

    public virtual ICollection<AccLinkageTrigger> AccLinkageTriggers { get; set; } = new List<AccLinkageTrigger>();

    public virtual AccLinkage? Linkage { get; set; }
}
