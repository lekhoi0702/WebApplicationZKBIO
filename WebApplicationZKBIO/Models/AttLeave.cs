using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttLeave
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

    public string? CloudImageUrl { get; set; }

    public double? Days { get; set; }

    public string? AuthDeptCode { get; set; }

    public string? AuthDeptId { get; set; }

    public string? AuthDeptName { get; set; }

    public DateTime? EndDatetime { get; set; }

    public string? FlowStatus { get; set; }

    public string? LeaveImagePath { get; set; }

    public int? LeaveLong { get; set; }

    public string? LeavetypeId { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPersonLastName { get; set; }

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public string? Remark { get; set; }

    public DateTime? StartDatetime { get; set; }
}
