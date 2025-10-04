using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwChannelDefinition
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public int? Version { get; set; }

    public string? Key { get; set; }

    public string? Category { get; set; }

    public string? DeploymentId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? TenantId { get; set; }

    public string? ResourceName { get; set; }

    public string? Description { get; set; }

    public string? Type { get; set; }

    public string? Implementation { get; set; }
}
