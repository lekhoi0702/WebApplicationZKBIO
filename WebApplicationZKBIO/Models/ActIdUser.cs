using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdUser
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? First { get; set; }

    public string? Last { get; set; }

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? Pwd { get; set; }

    public string? PictureId { get; set; }

    public string? TenantId { get; set; }

    public virtual ICollection<ActIdGroup> Groups { get; set; } = new List<ActIdGroup>();
}
