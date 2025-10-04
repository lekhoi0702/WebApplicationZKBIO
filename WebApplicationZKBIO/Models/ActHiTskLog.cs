using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiTskLog
{
    public decimal Id { get; set; }

    public string? Type { get; set; }

    public string TaskId { get; set; } = null!;

    public DateTime TimeStamp { get; set; }

    public string? UserId { get; set; }

    public string? Data { get; set; }

    public string? ExecutionId { get; set; }

    public string? ProcInstId { get; set; }

    public string? ProcDefId { get; set; }

    public string? ScopeId { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? TenantId { get; set; }
}
