using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwRuBatch
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string Type { get; set; } = null!;

    public string? SearchKey { get; set; }

    public string? SearchKey2 { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime? CompleteTime { get; set; }

    public string? Status { get; set; }

    public string? BatchDocId { get; set; }

    public string? TenantId { get; set; }

    public virtual ICollection<FlwRuBatchPart> FlwRuBatchParts { get; set; } = new List<FlwRuBatchPart>();
}
