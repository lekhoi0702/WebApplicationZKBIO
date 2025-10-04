using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkEntranceArea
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

    public string? Name { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? ParkingAreaId { get; set; }

    public virtual ICollection<ParkPavilio> ParkPavilios { get; set; } = new List<ParkPavilio>();

    public virtual ParkParkingArea? ParkingArea { get; set; }

    public virtual ICollection<ParkAuthorize> Authorizes { get; set; } = new List<ParkAuthorize>();
}
