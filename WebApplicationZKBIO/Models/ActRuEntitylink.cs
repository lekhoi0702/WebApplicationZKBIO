using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActRuEntitylink
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? LinkType { get; set; }

    public string? ScopeId { get; set; }

    public string? SubScopeId { get; set; }

    public string? ScopeType { get; set; }

    public string? ScopeDefinitionId { get; set; }

    public string? ParentElementId { get; set; }

    public string? RefScopeId { get; set; }

    public string? RefScopeType { get; set; }

    public string? RefScopeDefinitionId { get; set; }

    public string? RootScopeId { get; set; }

    public string? RootScopeType { get; set; }

    public string? HierarchyType { get; set; }
}
