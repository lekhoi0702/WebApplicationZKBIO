using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActEvtLog
{
    public decimal LogNr { get; set; }

    public string? Type { get; set; }

    public string? ProcDefId { get; set; }

    public string? ProcInstId { get; set; }

    public string? ExecutionId { get; set; }

    public string? TaskId { get; set; }

    public DateTime TimeStamp { get; set; }

    public string? UserId { get; set; }

    public byte[]? Data { get; set; }

    public string? LockOwner { get; set; }

    public DateTime? LockTime { get; set; }

    public byte? IsProcessed { get; set; }
}
