using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuExecution
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? ProcInstId { get; set; }

    public string? BusinessKey { get; set; }

    public string? ParentId { get; set; }

    public string? ProcDefId { get; set; }

    public string? SuperExec { get; set; }

    public string? RootProcInstId { get; set; }

    public string? ActId { get; set; }

    public byte? IsActive { get; set; }

    public byte? IsConcurrent { get; set; }

    public byte? IsScope { get; set; }

    public byte? IsEventScope { get; set; }

    public byte? IsMiRoot { get; set; }

    public byte? SuspensionState { get; set; }

    public int? CachedEntState { get; set; }

    public string? TenantId { get; set; }

    public string? Name { get; set; }

    public string? StartActId { get; set; }

    public DateTime? StartTime { get; set; }

    public string? StartUserId { get; set; }

    public DateTime? LockTime { get; set; }

    public string? LockOwner { get; set; }

    public byte? IsCountEnabled { get; set; }

    public int? EvtSubscrCount { get; set; }

    public int? TaskCount { get; set; }

    public int? JobCount { get; set; }

    public int? TimerJobCount { get; set; }

    public int? SuspJobCount { get; set; }

    public int? DeadletterJobCount { get; set; }

    public int? ExternalWorkerJobCount { get; set; }

    public int? VarCount { get; set; }

    public int? IdLinkCount { get; set; }

    public string? CallbackId { get; set; }

    public string? CallbackType { get; set; }

    public string? ReferenceId { get; set; }

    public string? ReferenceType { get; set; }

    public string? PropagatedStageInstId { get; set; }

    public string? BusinessStatus { get; set; }

    public virtual ICollection<ActRuDeadletterJob> ActRuDeadletterJobExecutions { get; set; } = new List<ActRuDeadletterJob>();

    public virtual ICollection<ActRuDeadletterJob> ActRuDeadletterJobProcessInstances { get; set; } = new List<ActRuDeadletterJob>();

    public virtual ICollection<ActRuEventSubscr> ActRuEventSubscrs { get; set; } = new List<ActRuEventSubscr>();

    public virtual ICollection<ActRuIdentitylink> ActRuIdentitylinks { get; set; } = new List<ActRuIdentitylink>();

    public virtual ICollection<ActRuJob> ActRuJobExecutions { get; set; } = new List<ActRuJob>();

    public virtual ICollection<ActRuJob> ActRuJobProcessInstances { get; set; } = new List<ActRuJob>();

    public virtual ICollection<ActRuSuspendedJob> ActRuSuspendedJobExecutions { get; set; } = new List<ActRuSuspendedJob>();

    public virtual ICollection<ActRuSuspendedJob> ActRuSuspendedJobProcessInstances { get; set; } = new List<ActRuSuspendedJob>();

    public virtual ICollection<ActRuTask> ActRuTaskExecutions { get; set; } = new List<ActRuTask>();

    public virtual ICollection<ActRuTask> ActRuTaskProcInsts { get; set; } = new List<ActRuTask>();

    public virtual ICollection<ActRuTimerJob> ActRuTimerJobExecutions { get; set; } = new List<ActRuTimerJob>();

    public virtual ICollection<ActRuTimerJob> ActRuTimerJobProcessInstances { get; set; } = new List<ActRuTimerJob>();

    public virtual ICollection<ActRuVariable> ActRuVariableExecutions { get; set; } = new List<ActRuVariable>();

    public virtual ICollection<ActRuVariable> ActRuVariableProcInsts { get; set; } = new List<ActRuVariable>();

    public virtual ICollection<ActRuExecution> InverseParent { get; set; } = new List<ActRuExecution>();

    public virtual ICollection<ActRuExecution> InverseSuperExecNavigation { get; set; } = new List<ActRuExecution>();

    public virtual ActRuExecution? Parent { get; set; }

    public virtual ActReProcdef? ProcDef { get; set; }

    public virtual ActRuExecution? SuperExecNavigation { get; set; }
}
