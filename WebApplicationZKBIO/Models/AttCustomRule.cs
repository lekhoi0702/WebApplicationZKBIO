using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttCustomRule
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

    public string? CountOvertime { get; set; }

    public string? CrossDay { get; set; }

    public string? LateAndEarly { get; set; }

    public string? MaxovertimeMinutes { get; set; }

    public string? MaxovertimeType { get; set; }

    public string? RuleName { get; set; }

    public string? RuleType { get; set; }

    public string? ShortestOvertimeMinutes { get; set; }

    public string? SignBreakTime { get; set; }

    public string? SignIn { get; set; }

    public string? SignOut { get; set; }

    public string? SmartFindClass { get; set; }
}
