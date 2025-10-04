using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttAutoexport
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

    public string? AuthAreaId { get; set; }

    public string? AuthDeptId { get; set; }

    public string? EmailContent { get; set; }

    public string? EmailRecipients { get; set; }

    public string? EmailSubject { get; set; }

    public string? EmailType { get; set; }

    public string? FileContentFormat { get; set; }

    public string? FileDateFormat { get; set; }

    public string? FileFieldConvert { get; set; }

    public string? FileName { get; set; }

    public string? FileTimeFormat { get; set; }

    public string? FileType { get; set; }

    public string? FtpPassword { get; set; }

    public int? FtpPort { get; set; }

    public string? FtpUrl { get; set; }

    public string? FtpUsername { get; set; }

    public string? JobClass { get; set; }

    public string? JobCron { get; set; }

    public string? JobName { get; set; }

    public string? JobStatus { get; set; }

    public string? ReportType { get; set; }

    public string? SendFormat { get; set; }

    public string? TimeSendFrequency { get; set; }

    public string? TimeSendInterval { get; set; }
}
