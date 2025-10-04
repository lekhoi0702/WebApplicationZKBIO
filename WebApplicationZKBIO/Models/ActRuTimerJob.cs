using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuTimerJob
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Category { get; set; }

    public string Type { get; set; } = null!;

    public DateTime? LockExpTime { get; set; }

    public string? LockOwner { get; set; }

    public bool? Exclusive { get; set; }

    public string? ExecutionId { get; set; }

    public string? ProcessInstanceId { get; set; }

    public string? ProcDefId { get; set; }

    public string? ElementId { get; set; }

    public string? ElementName { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public string? CorrelationId { get; set; }

    public int? Retries { get; set; }

    public string? ExceptionStackId { get; set; }

    public string? ExceptionMsg { get; set; }

    public DateTime? Duedate { get; set; }

    public string? Repeat { get; set; }

    public string? HandlerType { get; set; }

    public string? HandlerCfg { get; set; }

    public string? CustomValuesId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? TenantId { get; set; }

    public virtual ActGeBytearray? CustomValues { get; set; }

    public virtual ActGeBytearray? ExceptionStack { get; set; }

    public virtual ActRuExecution? Execution { get; set; }

    public virtual ActReProcdef? ProcDef { get; set; }

    public virtual ActRuExecution? ProcessInstance { get; set; }
}
