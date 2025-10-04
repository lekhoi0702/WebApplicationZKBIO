using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthUser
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

    public string? Email { get; set; }

    public bool? InitFlag { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStaff { get; set; }

    public bool? IsSuperuser { get; set; }

    public string? LastName { get; set; }

    public string? LoginPwd { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public DateTime? PwdCreateTime { get; set; }

    public string? PwdInitFlag { get; set; }

    public string? Salt { get; set; }

    public int? UserLoginLimit { get; set; }

    public string? UserType { get; set; }

    public string? Username { get; set; }

    public virtual ICollection<AuthBiotemplate> AuthBiotemplates { get; set; } = new List<AuthBiotemplate>();

    public virtual ICollection<AuthArea> AuthAreas { get; set; } = new List<AuthArea>();

    public virtual ICollection<AuthDepartment> AuthDepts { get; set; } = new List<AuthDepartment>();

    public virtual ICollection<AuthRole> AuthRoles { get; set; } = new List<AuthRole>();
}
