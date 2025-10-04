using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiVarinst
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? ProcInstId { get; set; }

    public string? ExecutionId { get; set; }

    public string? TaskId { get; set; }

    public string Name { get; set; } = null!;

    public string? VarType { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? BytearrayId { get; set; }

    public double? Double { get; set; }

    public decimal? Long { get; set; }

    public string? Text { get; set; }

    public string? Text2 { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastUpdatedTime { get; set; }
}
