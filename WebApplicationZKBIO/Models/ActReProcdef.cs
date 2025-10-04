using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActReProcdef
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Category { get; set; }

    public string? Name { get; set; }

    public string Key { get; set; } = null!;

    public int Version { get; set; }

    public string? DeploymentId { get; set; }

    public string? ResourceName { get; set; }

    public string? DgrmResourceName { get; set; }

    public string? Description { get; set; }

    public byte? HasStartFormKey { get; set; }

    public byte? HasGraphicalNotation { get; set; }

    public byte? SuspensionState { get; set; }

    public string? TenantId { get; set; }

    public string? DerivedFrom { get; set; }

    public string? DerivedFromRoot { get; set; }

    public int DerivedVersion { get; set; }

    public string? EngineVersion { get; set; }

    public virtual ActProcdefInfo? ActProcdefInfo { get; set; }

    public virtual ICollection<ActRuDeadletterJob> ActRuDeadletterJobs { get; set; } = new List<ActRuDeadletterJob>();

    public virtual ICollection<ActRuExecution> ActRuExecutions { get; set; } = new List<ActRuExecution>();

    public virtual ICollection<ActRuIdentitylink> ActRuIdentitylinks { get; set; } = new List<ActRuIdentitylink>();

    public virtual ICollection<ActRuJob> ActRuJobs { get; set; } = new List<ActRuJob>();

    public virtual ICollection<ActRuSuspendedJob> ActRuSuspendedJobs { get; set; } = new List<ActRuSuspendedJob>();

    public virtual ICollection<ActRuTask> ActRuTasks { get; set; } = new List<ActRuTask>();

    public virtual ICollection<ActRuTimerJob> ActRuTimerJobs { get; set; } = new List<ActRuTimerJob>();
}
