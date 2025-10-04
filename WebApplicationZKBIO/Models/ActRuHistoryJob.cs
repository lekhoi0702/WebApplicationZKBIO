using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuHistoryJob
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public DateTime? LockExpTime { get; set; }

    public string? LockOwner { get; set; }

    public int? Retries { get; set; }

    public string? ExceptionStackId { get; set; }

    public string? ExceptionMsg { get; set; }

    public string? HandlerType { get; set; }

    public string? HandlerCfg { get; set; }

    public string? CustomValuesId { get; set; }

    public string? AdvHandlerCfgId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? ScopeType { get; set; }

    public string? TenantId { get; set; }
}
