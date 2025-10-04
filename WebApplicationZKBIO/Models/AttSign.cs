using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttSign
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

    public string? AfterSignRecord { get; set; }

    public string? AttState { get; set; }

    public string? BeforeSignRecord { get; set; }

    public string? BusinessKey { get; set; }

    public string? AuthDeptId { get; set; }

    public string? FlowStatus { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPersonPin { get; set; }

    public string? Remark { get; set; }

    public DateTime? SignDatetime { get; set; }
}
