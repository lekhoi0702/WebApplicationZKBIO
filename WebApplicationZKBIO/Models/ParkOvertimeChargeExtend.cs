using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkOvertimeChargeExtend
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

    public double? Amount { get; set; }

    public short? IncludeRetentionTime { get; set; }

    public short? RetentionTime { get; set; }

    public string? CarTypeId { get; set; }

    public string? ParkOvertimeChargeId { get; set; }

    public virtual ParkCarType? CarType { get; set; }

    public virtual ParkOvertimeCharge? ParkOvertimeCharge { get; set; }
}
