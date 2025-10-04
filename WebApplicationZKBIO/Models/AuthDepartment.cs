using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthDepartment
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

    public string Code { get; set; } = null!;

    public string? InitCode { get; set; }

    public string Name { get; set; } = null!;

    public int? Sort { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<AuthDepartment> InverseParent { get; set; } = new List<AuthDepartment>();

    public virtual AuthDepartment? Parent { get; set; }

    public virtual ICollection<AuthUser> AuthUsers { get; set; } = new List<AuthUser>();
}
