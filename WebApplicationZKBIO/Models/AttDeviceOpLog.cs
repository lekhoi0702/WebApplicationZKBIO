using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttDeviceOpLog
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

    public string? DevSn { get; set; }

    public string? OpContent { get; set; }

    public DateTime? OpTime { get; set; }

    public string? OpType { get; set; }

    public string? OpValue1 { get; set; }

    public string? OpValue2 { get; set; }

    public string? OpValue3 { get; set; }

    public string? OpValueContent1 { get; set; }

    public string? OpValueContent2 { get; set; }

    public string? OpValueContent3 { get; set; }

    public string? OpWhoContent { get; set; }

    public string? OpWhoValue { get; set; }

    public string? OperatorPin { get; set; }

    public string? OperatorName { get; set; }
}
