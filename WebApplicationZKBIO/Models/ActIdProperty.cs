using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdProperty
{
    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public int? Rev { get; set; }
}
