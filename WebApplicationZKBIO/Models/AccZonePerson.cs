using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccZonePerson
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

    public string? CardNo { get; set; }

    public string? PersDepartmentId { get; set; }

    public string? PersDepartmentName { get; set; }

    public string LastAccessReader { get; set; } = null!;

    public DateTime LastAccessTime { get; set; }

    public string? LastName { get; set; }

    public string PersPersonId { get; set; } = null!;

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public string? AccZoneId { get; set; }

    public string AccZoneName { get; set; } = null!;
}
