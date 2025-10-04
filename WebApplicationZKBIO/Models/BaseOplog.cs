using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class BaseOplog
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

    public string? Content { get; set; }

    public int? CostTime { get; set; }

    public string? OpIp { get; set; }

    public string? OpObject { get; set; }

    public short? OpResult { get; set; }

    public string? OpSys { get; set; }

    public DateTime? OpTime { get; set; }

    public string? OpType { get; set; }

    public string? OpUserId { get; set; }

    public string? OpUsername { get; set; }

    public string? Remark { get; set; }
}
