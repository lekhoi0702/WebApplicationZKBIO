using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersLeaveperson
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

    public string? GroupId { get; set; }

    public string AuthDeptCode { get; set; } = null!;

    public string AuthDeptId { get; set; } = null!;

    public string AuthDeptName { get; set; } = null!;

    public DateTime? HireDate { get; set; }

    public bool? IsAttendance { get; set; }

    public string? LastName { get; set; }

    public DateTime LeaveDate { get; set; }

    public string? LeaveReason { get; set; }

    public int LeavetypeId { get; set; }

    public string? Name { get; set; }

    public string Pin { get; set; } = null!;
}
