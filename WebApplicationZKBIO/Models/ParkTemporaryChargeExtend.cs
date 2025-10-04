using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkTemporaryChargeExtend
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

    public short? CrossDay { get; set; }

    public string? EndTime { get; set; }

    public double? FirsttimeCharge { get; set; }

    public short? FirstUnittime { get; set; }

    public short? HourLong { get; set; }

    public double? MaximumCharge { get; set; }

    public short? PayPerView { get; set; }

    public short? PeriodNumber { get; set; }

    public string? StartTime { get; set; }

    public short? UnitTime { get; set; }

    public double? UnitTimeCharge { get; set; }

    public string? TemporaryChargeId { get; set; }

    public virtual ParkTemporaryCharge? TemporaryCharge { get; set; }
}
