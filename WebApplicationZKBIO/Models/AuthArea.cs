using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthArea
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

    public bool? InitFlag { get; set; }

    public string Name { get; set; } = null!;

    public string? Remark { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<AuthArea> InverseParent { get; set; } = new List<AuthArea>();

    public virtual AuthArea? Parent { get; set; }

    public virtual ICollection<AuthUser> AuthUsers { get; set; } = new List<AuthUser>();
}
