using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdGroup
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    public virtual ICollection<ActIdUser> Users { get; set; } = new List<ActIdUser>();
}
