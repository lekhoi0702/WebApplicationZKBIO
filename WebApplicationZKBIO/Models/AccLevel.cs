using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccLevel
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

    public long? BusinessId { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? InitFlag { get; set; }

    public string? Name { get; set; }

    public DateTime? StartDate { get; set; }

    public string? TimesegId { get; set; }

    public virtual ICollection<AccLevelDept> AccLevelDepts { get; set; } = new List<AccLevelDept>();

    public virtual ICollection<AccLevelDoor> AccLevelDoors { get; set; } = new List<AccLevelDoor>();

    public virtual ICollection<AccLevelPerson> AccLevelPeople { get; set; } = new List<AccLevelPerson>();
}
