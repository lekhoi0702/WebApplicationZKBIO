using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccCombopenDoor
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

    public long? BusinessId { get; set; }

    public string Name { get; set; } = null!;

    public string DoorId { get; set; } = null!;

    public virtual ICollection<AccCombopenComb> AccCombopenCombs { get; set; } = new List<AccCombopenComb>();

    public virtual AccDoor Door { get; set; } = null!;
}
