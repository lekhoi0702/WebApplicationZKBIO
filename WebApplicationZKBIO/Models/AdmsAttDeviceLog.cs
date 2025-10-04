using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AdmsAttDeviceLog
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

    public string? Pin { get; set; }

    public string? RecordStatus { get; set; }

    public string? RecordTime { get; set; }

    public string? Sn { get; set; }

    public string? VerifyType { get; set; }
}
