using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthPermission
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

    public string? ActionLink { get; set; }

    public string? Available { get; set; }

    public string? Code { get; set; }

    public string? Img { get; set; }

    public string? ImgHover { get; set; }

    public string? Name { get; set; }

    public int? OrderNo { get; set; }

    public string? Permission { get; set; }

    public string? ResourceType { get; set; }

    public string? AuthPermissionParentId { get; set; }

    public virtual AuthPermission? AuthPermissionParent { get; set; }

    public virtual ICollection<AuthPermission> InverseAuthPermissionParent { get; set; } = new List<AuthPermission>();

    public virtual ICollection<AuthRole> AuthRoles { get; set; } = new List<AuthRole>();
}
