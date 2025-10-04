using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccGloballinkage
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

    public bool Enabled { get; set; }

    public DateTime? EndTime { get; set; }

    public short? IsApplyToAll { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? StartTime { get; set; }

    public string? TimesegId { get; set; }

    public virtual ICollection<AccGloballinkageIa> AccGloballinkageIa { get; set; } = new List<AccGloballinkageIa>();

    public virtual ICollection<AccGloballinkageIn> AccGloballinkageIns { get; set; } = new List<AccGloballinkageIn>();

    public virtual ICollection<AccGloballinkageMedium> AccGloballinkageMedia { get; set; } = new List<AccGloballinkageMedium>();

    public virtual ICollection<AccGloballinkageOut> AccGloballinkageOuts { get; set; } = new List<AccGloballinkageOut>();

    public virtual ICollection<AccGloballinkagePerson> AccGloballinkagePeople { get; set; } = new List<AccGloballinkagePerson>();

    public virtual ICollection<AccGloballinkageTrigger> AccGloballinkageTriggers { get; set; } = new List<AccGloballinkageTrigger>();

    public virtual ICollection<AccGloballinkageVid> AccGloballinkageVids { get; set; } = new List<AccGloballinkageVid>();
}
