using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccMusterpointReport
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

    public string? AreaName { get; set; }

    public string? DeptCode { get; set; }

    public string? DeptName { get; set; }

    public DateTime? EnterTime { get; set; }

    public string? LastName { get; set; }

    public string? MobilePhone { get; set; }

    public string? MusterPointId { get; set; }

    public string? MusterPointName { get; set; }

    public string? Name { get; set; }

    public string? PersonPin { get; set; }

    public string? SignPointName { get; set; }

    public string? Status { get; set; }
}
