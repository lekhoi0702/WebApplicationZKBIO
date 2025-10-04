using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkChangeShift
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

    public double? AdvanceAmount { get; set; }

    public double? DiscountAmount { get; set; }

    public string? DutyId { get; set; }

    public string? DutyName { get; set; }

    public DateTime? EndTime { get; set; }

    public long? FreeoutCarNum { get; set; }

    public long? OpenByHandNum { get; set; }

    public DateTime? StartTime { get; set; }

    public double? TotalAmount { get; set; }

    public double? Turnover { get; set; }

    public string? WorkrecordId { get; set; }

    public virtual ICollection<ParkFinancialStatement> ParkFinancialStatements { get; set; } = new List<ParkFinancialStatement>();
}
