using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiDetail
{
    public string Id { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string? ProcInstId { get; set; }

    public string? ExecutionId { get; set; }

    public string? TaskId { get; set; }

    public string? ActInstId { get; set; }

    public string Name { get; set; } = null!;

    public string? VarType { get; set; }

    public int? Rev { get; set; }

    public DateTime Time { get; set; }

    public string? BytearrayId { get; set; }

    public double? Double { get; set; }

    public decimal? Long { get; set; }

    public string? Text { get; set; }

    public string? Text2 { get; set; }
}
