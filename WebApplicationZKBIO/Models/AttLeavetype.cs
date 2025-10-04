using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttLeavetype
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

    public string? Color { get; set; }

    public double? ConvertCount { get; set; }

    public string? ConvertType { get; set; }

    public string? ConvertUnit { get; set; }

    public bool? EnableMaxDays { get; set; }

    public bool? InitFlag { get; set; }

    public bool? IsDeductWorkLong { get; set; }

    public string? LeavetypeName { get; set; }

    public string? LeavetypeNo { get; set; }

    public string? Mark { get; set; }

    public int? MaxDays { get; set; }

    public int? SortNo { get; set; }

    public string? Symbol { get; set; }
}
