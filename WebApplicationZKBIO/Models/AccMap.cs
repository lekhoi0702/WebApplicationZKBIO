using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccMap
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

    public string? AuthAreaId { get; set; }

    public double? Height { get; set; }

    public string MapPath { get; set; } = null!;

    public string Name { get; set; } = null!;

    public double? Width { get; set; }

    public virtual ICollection<AccMapPo> AccMapPos { get; set; } = new List<AccMapPo>();
}
