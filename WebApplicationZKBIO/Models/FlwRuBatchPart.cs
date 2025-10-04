using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwRuBatchPart
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? BatchId { get; set; }

    public string Type { get; set; } = null!;

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? SearchKey { get; set; }

    public string? SearchKey2 { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime? CompleteTime { get; set; }

    public string? Status { get; set; }

    public string? ResultDocId { get; set; }

    public string? TenantId { get; set; }

    public virtual FlwRuBatch? Batch { get; set; }
}
