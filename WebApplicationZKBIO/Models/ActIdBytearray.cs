using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdBytearray
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? Name { get; set; }

    public byte[]? Bytes { get; set; }
}
