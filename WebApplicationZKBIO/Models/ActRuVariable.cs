using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuVariable
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string Type { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? ExecutionId { get; set; }

    public string? ProcInstId { get; set; }

    public string? TaskId { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? BytearrayId { get; set; }

    public double? Double { get; set; }

    public decimal? Long { get; set; }

    public string? Text { get; set; }

    public string? Text2 { get; set; }

    public virtual ActGeBytearray? Bytearray { get; set; }

    public virtual ActRuExecution? Execution { get; set; }

    public virtual ActRuExecution? ProcInst { get; set; }
}
