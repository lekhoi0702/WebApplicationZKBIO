using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuActinst
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string ProcDefId { get; set; } = null!;

    public string ProcInstId { get; set; } = null!;

    public string ExecutionId { get; set; } = null!;

    public string ActId { get; set; } = null!;

    public string? TaskId { get; set; }

    public string? CallProcInstId { get; set; }

    public string? ActName { get; set; }

    public string ActType { get; set; } = null!;

    public string? Assignee { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public decimal? Duration { get; set; }

    public int? TransactionOrder { get; set; }

    public string? DeleteReason { get; set; }

    public string? TenantId { get; set; }
}
