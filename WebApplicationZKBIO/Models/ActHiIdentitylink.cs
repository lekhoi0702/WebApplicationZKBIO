using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActHiIdentitylink
{
    public string Id { get; set; } = null!;

    public string? GroupId { get; set; }

    public string? Type { get; set; }

    public string? UserId { get; set; }

    public string? TaskId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? ProcInstId { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }
}
