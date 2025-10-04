using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuTask
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? ExecutionId { get; set; }

    public string? ProcInstId { get; set; }

    public string? ProcDefId { get; set; }

    public string? TaskDefId { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public string? PropagatedStageInstId { get; set; }

    public string? Name { get; set; }

    public string? ParentTaskId { get; set; }

    public string? Description { get; set; }

    public string? TaskDefKey { get; set; }

    public string? Owner { get; set; }

    public string? Assignee { get; set; }

    public string? Delegation { get; set; }

    public int? Priority { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? DueDate { get; set; }

    public string? Category { get; set; }

    public int? SuspensionState { get; set; }

    public string? TenantId { get; set; }

    public string? FormKey { get; set; }

    public DateTime? ClaimTime { get; set; }

    public byte? IsCountEnabled { get; set; }

    public int? VarCount { get; set; }

    public int? IdLinkCount { get; set; }

    public int? SubTaskCount { get; set; }

    public virtual ICollection<ActRuIdentitylink> ActRuIdentitylinks { get; set; } = new List<ActRuIdentitylink>();

    public virtual ActRuExecution? Execution { get; set; }

    public virtual ActReProcdef? ProcDef { get; set; }

    public virtual ActRuExecution? ProcInst { get; set; }
}
