using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkPerson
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

    public string? AuthDeptId { get; set; }

    public string? AuthDeptName { get; set; }

    public short? PeopleType { get; set; }

    public short? PersEnabled { get; set; }

    public string? PersMobilePhone { get; set; }

    public string PersPersonId { get; set; } = null!;

    public string? PersPersonLastname { get; set; }

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public virtual ICollection<ParkAuthorize> ParkAuthorizes { get; set; } = new List<ParkAuthorize>();

    public virtual ICollection<ParkCarNumber> ParkCarNumbers { get; set; } = new List<ParkCarNumber>();
}
