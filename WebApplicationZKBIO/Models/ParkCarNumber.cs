using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkCarNumber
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

    public string? CarArea { get; set; }

    public string? CarNumber { get; set; }

    public string? CardNo { get; set; }

    public string? ParkingLot { get; set; }

    public string? SourceType { get; set; }

    public string? PersonId { get; set; }

    public virtual ICollection<ParkAuthorize> ParkAuthorizes { get; set; } = new List<ParkAuthorize>();

    public virtual ParkPerson? Person { get; set; }
}
