using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwEventResource
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? DeploymentId { get; set; }

    public byte[]? ResourceBytes { get; set; }
}
