using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdPriv
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<ActIdPrivMapping> ActIdPrivMappings { get; set; } = new List<ActIdPrivMapping>();
}
