using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuIdentitylink
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? GroupId { get; set; }

    public string? Type { get; set; }

    public string? UserId { get; set; }

    public string? TaskId { get; set; }

    public string? ProcInstId { get; set; }

    public string? ProcDefId { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public virtual ActReProcdef? ProcDef { get; set; }

    public virtual ActRuExecution? ProcInst { get; set; }

    public virtual ActRuTask? Task { get; set; }
}
