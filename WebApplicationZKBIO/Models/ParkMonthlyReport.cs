using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkMonthlyReport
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

    public double? ActualAmount { get; set; }

    public double? AuthAmount { get; set; }

    public double? DiscountAmount { get; set; }

    public long? FreeoutCarNum { get; set; }

    public double? OnlineAmount { get; set; }

    public long? OpenByHandNum { get; set; }

    public double? PavilioAmount { get; set; }

    public string? RecordTime { get; set; }

    public double? Turnover { get; set; }
}
