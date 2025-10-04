using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccGloballinkageTrigger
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

    public short TriggerCond { get; set; }

    public string TriggerCondName { get; set; } = null!;

    public string? LinkageId { get; set; }

    public virtual AccGloballinkage? Linkage { get; set; }
}
