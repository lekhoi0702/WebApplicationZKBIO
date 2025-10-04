using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AuthApiLog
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

    public string? ClientToken { get; set; }

    public int? CostTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? RequestIp { get; set; }

    public string? RequestParams { get; set; }

    public string? RequestResult { get; set; }

    public string? RequestUrl { get; set; }

    public DateTime? StartTime { get; set; }
}
