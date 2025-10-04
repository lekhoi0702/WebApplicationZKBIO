using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AdmsDevcmd
{
    public string Id { get; set; } = null!;

    public string? AppId { get; set; }

    public string? BioTblId { get; set; }

    public string? CompanyId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? CreaterCode { get; set; }

    public string? CreaterId { get; set; }

    public string? CreaterName { get; set; }

    public int? OpVersion { get; set; }

    public DateTime? UpdateTime { get; set; }

    public string? UpdaterCode { get; set; }

    public string? UpdaterId { get; set; }

    public string? UpdaterName { get; set; }

    public string? AppName { get; set; }

    public long? CmdId { get; set; }

    public short? CommType { get; set; }

    public DateTime CommitTime { get; set; }

    public string Content { get; set; } = null!;

    public bool? IsImme { get; set; }

    public string? Remark { get; set; }

    public DateTime? ReturnTime { get; set; }

    public int? ReturnValue { get; set; }

    public string? Sn { get; set; }

    public bool? Sync { get; set; }
}
