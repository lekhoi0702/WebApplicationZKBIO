using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttPerson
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

    public int? AnnualAdjustDays { get; set; }

    public int? AnnualLeaveDays { get; set; }

    public DateTime? AnnualValidDate { get; set; }

    public string? AuthDeptCode { get; set; }

    public string? AuthDeptId { get; set; }

    public string? AuthDeptName { get; set; }

    public string? GroupId { get; set; }

    public DateTime? HireDate { get; set; }

    public bool? IsAttendance { get; set; }

    public short? PerDevAuth { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPersonLastname { get; set; }

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public short? VerifyMode { get; set; }

    public string? WorkLong { get; set; }
}
