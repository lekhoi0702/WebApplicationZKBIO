using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiProcinst
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string ProcInstId { get; set; } = null!;

    public string? BusinessKey { get; set; }

    public string ProcDefId { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public decimal? Duration { get; set; }

    public string? StartUserId { get; set; }

    public string? StartActId { get; set; }

    public string? EndActId { get; set; }

    public string? SuperProcessInstanceId { get; set; }

    public string? DeleteReason { get; set; }

    public string? TenantId { get; set; }

    public string? Name { get; set; }

    public string? CallbackId { get; set; }

    public string? CallbackType { get; set; }

    public string? ReferenceId { get; set; }

    public string? ReferenceType { get; set; }

    public string? PropagatedStageInstId { get; set; }

    public string? BusinessStatus { get; set; }
}
