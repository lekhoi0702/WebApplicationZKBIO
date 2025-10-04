using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkTemporaryCharge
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

    public short? BestraddleTime { get; set; }

    public short? ChargeMode { get; set; }

    public short? CysFreeminute { get; set; }

    public short? EnableScrollingBilling { get; set; }

    public short? FreeMinutes { get; set; }

    public short? IncludingFlag { get; set; }

    public bool? InitFlag { get; set; }

    public double? MaxfeePreday { get; set; }

    public string? Name { get; set; }

    public short? NaturalDays { get; set; }

    public double? RollingChargeLimit { get; set; }

    public string? CarTypeId { get; set; }

    public virtual ParkCarType? CarType { get; set; }

    public virtual ICollection<ParkTemporaryChargeExtend> ParkTemporaryChargeExtends { get; set; } = new List<ParkTemporaryChargeExtend>();
}
