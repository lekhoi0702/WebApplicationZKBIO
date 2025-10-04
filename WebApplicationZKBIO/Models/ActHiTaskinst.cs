using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiTaskinst
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? ProcDefId { get; set; }

    public string? TaskDefId { get; set; }

    public string? TaskDefKey { get; set; }

    public string? ProcInstId { get; set; }

    public string? ExecutionId { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public string? PropagatedStageInstId { get; set; }

    public string? Name { get; set; }

    public string? ParentTaskId { get; set; }

    public string? Description { get; set; }

    public string? Owner { get; set; }

    public string? Assignee { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? ClaimTime { get; set; }

    public DateTime? EndTime { get; set; }

    public decimal? Duration { get; set; }

    public string? DeleteReason { get; set; }

    public int? Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public string? FormKey { get; set; }

    public string? Category { get; set; }

    public string? TenantId { get; set; }

    public DateTime? LastUpdatedTime { get; set; }
}
