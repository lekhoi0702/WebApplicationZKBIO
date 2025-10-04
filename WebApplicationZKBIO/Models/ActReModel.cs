using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActReModel
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Name { get; set; }

    public string? Key { get; set; }

    public string? Category { get; set; }

    public DateTime? CreateTime { get; set; }

    public DateTime? LastUpdateTime { get; set; }

    public int? Version { get; set; }

    public string? MetaInfo { get; set; }

    public string? DeploymentId { get; set; }

    public string? EditorSourceValueId { get; set; }

    public string? EditorSourceExtraValueId { get; set; }

    public string? TenantId { get; set; }

    public virtual ActReDeployment? Deployment { get; set; }

    public virtual ActGeBytearray? EditorSourceExtraValue { get; set; }

    public virtual ActGeBytearray? EditorSourceValue { get; set; }
}
