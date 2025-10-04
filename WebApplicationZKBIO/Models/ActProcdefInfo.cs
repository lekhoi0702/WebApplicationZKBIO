using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActProcdefInfo
{
    public string Id { get; set; } = null!;

    public string ProcDefId { get; set; } = null!;

    public int? Rev { get; set; }

    public string? InfoJsonId { get; set; }

    public virtual ActGeBytearray? InfoJson { get; set; }

    public virtual ActReProcdef ProcDef { get; set; } = null!;
}
