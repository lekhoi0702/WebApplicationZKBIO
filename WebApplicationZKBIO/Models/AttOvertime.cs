using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttOvertime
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

    public string? BusinessKey { get; set; }

    public string? AuthDeptId { get; set; }

    public DateTime? EndDatetime { get; set; }

    public string? FlowStatus { get; set; }

    public int? OvertimeLong { get; set; }

    public short? OvertimeSign { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPersonPin { get; set; }

    public string? Remark { get; set; }

    public DateTime? StartDatetime { get; set; }
}
