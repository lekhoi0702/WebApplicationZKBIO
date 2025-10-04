using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccMapPo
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

    public string EntityId { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public double? LeftX { get; set; }

    public double? TopY { get; set; }

    public double? Width { get; set; }

    public string? MapId { get; set; }

    public virtual AccMap? Map { get; set; }
}
