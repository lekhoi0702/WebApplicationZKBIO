using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActReDeployment
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Category { get; set; }

    public string? Key { get; set; }

    public string? TenantId { get; set; }

    public DateTime? DeployTime { get; set; }

    public string? DerivedFrom { get; set; }

    public string? DerivedFromRoot { get; set; }

    public string? ParentDeploymentId { get; set; }

    public string? EngineVersion { get; set; }

    public virtual ICollection<ActGeBytearray> ActGeBytearrays { get; set; } = new List<ActGeBytearray>();

    public virtual ICollection<ActReModel> ActReModels { get; set; } = new List<ActReModel>();
}
