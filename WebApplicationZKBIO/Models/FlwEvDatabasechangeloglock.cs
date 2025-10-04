using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class FlwEvDatabasechangeloglock
{
    public int Id { get; set; }

    public bool Locked { get; set; }

    public DateTime? Lockgranted { get; set; }

    public string? Lockedby { get; set; }
}
