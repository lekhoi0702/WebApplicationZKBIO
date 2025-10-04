using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActGeBytearray
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Name { get; set; }

    public string? DeploymentId { get; set; }

    public byte[]? Bytes { get; set; }

    public byte? Generated { get; set; }

    public virtual ICollection<ActProcdefInfo> ActProcdefInfos { get; set; } = new List<ActProcdefInfo>();

    public virtual ICollection<ActReModel> ActReModelEditorSourceExtraValues { get; set; } = new List<ActReModel>();

    public virtual ICollection<ActReModel> ActReModelEditorSourceValues { get; set; } = new List<ActReModel>();

    public virtual ICollection<ActRuDeadletterJob> ActRuDeadletterJobCustomValues { get; set; } = new List<ActRuDeadletterJob>();

    public virtual ICollection<ActRuDeadletterJob> ActRuDeadletterJobExceptionStacks { get; set; } = new List<ActRuDeadletterJob>();

    public virtual ICollection<ActRuExternalJob> ActRuExternalJobCustomValues { get; set; } = new List<ActRuExternalJob>();

    public virtual ICollection<ActRuExternalJob> ActRuExternalJobExceptionStacks { get; set; } = new List<ActRuExternalJob>();

    public virtual ICollection<ActRuJob> ActRuJobCustomValues { get; set; } = new List<ActRuJob>();

    public virtual ICollection<ActRuJob> ActRuJobExceptionStacks { get; set; } = new List<ActRuJob>();

    public virtual ICollection<ActRuSuspendedJob> ActRuSuspendedJobCustomValues { get; set; } = new List<ActRuSuspendedJob>();

    public virtual ICollection<ActRuSuspendedJob> ActRuSuspendedJobExceptionStacks { get; set; } = new List<ActRuSuspendedJob>();

    public virtual ICollection<ActRuTimerJob> ActRuTimerJobCustomValues { get; set; } = new List<ActRuTimerJob>();

    public virtual ICollection<ActRuTimerJob> ActRuTimerJobExceptionStacks { get; set; } = new List<ActRuTimerJob>();

    public virtual ICollection<ActRuVariable> ActRuVariables { get; set; } = new List<ActRuVariable>();

    public virtual ActReDeployment? Deployment { get; set; }
}
