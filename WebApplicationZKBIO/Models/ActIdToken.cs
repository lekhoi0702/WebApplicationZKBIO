using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ActIdToken
{
    public string Id { get; set; } = null!;

    public int? Rev { get; set; }

    public string? TokenValue { get; set; }

    public DateTime? TokenDate { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public string? UserId { get; set; }

    public string? TokenData { get; set; }
}
