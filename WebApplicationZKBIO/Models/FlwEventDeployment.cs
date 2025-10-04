using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwEventDeployment
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Category { get; set; }

    public DateTime? DeployTime { get; set; }

    public string? TenantId { get; set; }

    public string? ParentDeploymentId { get; set; }
}
