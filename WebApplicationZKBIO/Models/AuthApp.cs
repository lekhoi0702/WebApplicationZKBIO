using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthApp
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

    public string? AppKey { get; set; }

    public string? AppSecret { get; set; }

    public string? ApplicationId { get; set; }

    public string? LicenseId { get; set; }

    public string? Name { get; set; }

    public string? Remark { get; set; }

    public int? Status { get; set; }

    public string? Token { get; set; }

    public string? AuthAppType { get; set; }
}
