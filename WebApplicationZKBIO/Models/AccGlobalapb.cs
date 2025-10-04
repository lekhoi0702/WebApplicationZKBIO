using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccGlobalapb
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

    public short ApbType { get; set; }

    public short? ApplyTo { get; set; }

    public short IsResetApb { get; set; }

    public short? LockoutDuration { get; set; }

    public string Name { get; set; } = null!;

    public short OpendoorRule { get; set; }

    public string? ResetTime { get; set; }

    public string ZoneId { get; set; } = null!;

    public virtual ICollection<AccPersonGlobalapb> AccPersonGlobalapbs { get; set; } = new List<AccPersonGlobalapb>();

    public virtual AccZone Zone { get; set; } = null!;
}
