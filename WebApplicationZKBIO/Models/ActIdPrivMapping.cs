using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdPrivMapping
{
    public string Id { get; set; } = null!;

    public string PrivId { get; set; } = null!;

    public string? UserId { get; set; }

    public string? GroupId { get; set; }

    public virtual ActIdPriv Priv { get; set; } = null!;
}
