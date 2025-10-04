using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccLinkage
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

    public string Name { get; set; } = null!;

    public string DevId { get; set; } = null!;

    public virtual ICollection<AccLinkageIa> AccLinkageIa { get; set; } = new List<AccLinkageIa>();

    public virtual ICollection<AccLinkageInout> AccLinkageInouts { get; set; } = new List<AccLinkageInout>();

    public virtual ICollection<AccLinkageMedium> AccLinkageMedia { get; set; } = new List<AccLinkageMedium>();

    public virtual ICollection<AccLinkageTrigger> AccLinkageTriggers { get; set; } = new List<AccLinkageTrigger>();

    public virtual ICollection<AccLinkageVid> AccLinkageVids { get; set; } = new List<AccLinkageVid>();

    public virtual AccDevice Dev { get; set; } = null!;
}
