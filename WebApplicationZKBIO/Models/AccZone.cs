using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccZone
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

    public string Code { get; set; } = null!;

    public bool? Initflag { get; set; }

    public string Name { get; set; } = null!;

    public string? Remark { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<AccGlobalapb> AccGlobalapbs { get; set; } = new List<AccGlobalapb>();

    public virtual ICollection<AccOccupancy> AccOccupancies { get; set; } = new List<AccOccupancy>();

    public virtual ICollection<AccPersonlimitZone> AccPersonlimitZones { get; set; } = new List<AccPersonlimitZone>();

    public virtual ICollection<AccReaderZone> AccReaderZoneFromZones { get; set; } = new List<AccReaderZone>();

    public virtual ICollection<AccReaderZone> AccReaderZoneToZones { get; set; } = new List<AccReaderZone>();

    public virtual ICollection<AccZone> InverseParent { get; set; } = new List<AccZone>();

    public virtual AccZone? Parent { get; set; }
}
