using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiAttachment
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? UserId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Type { get; set; }

    public string? TaskId { get; set; }

    public string? ProcInstId { get; set; }

    public string? Url { get; set; }

    public string? ContentId { get; set; }

    public DateTime? Time { get; set; }
}
