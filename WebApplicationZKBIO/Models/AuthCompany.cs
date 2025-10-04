using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthCompany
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

    public string? AdminName { get; set; }

    public string? AdminPwd { get; set; }

    public int? AttDistance { get; set; }

    public string? CompanyAddress { get; set; }

    public string? CompanyName { get; set; }

    public string? ContactName { get; set; }

    public string? Email { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? Status { get; set; }

    public string? Telephone { get; set; }
}
