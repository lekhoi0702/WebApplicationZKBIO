using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkParkingArea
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

    public short? Areatype { get; set; }

    public string? Name { get; set; }

    public int? ParkingLot { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? Remark { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<ParkParkingArea> InverseParent { get; set; } = new List<ParkParkingArea>();

    public virtual ParkParkingArea? Parent { get; set; }

    public virtual ICollection<ParkDisplayDevice> ParkDisplayDevices { get; set; } = new List<ParkDisplayDevice>();

    public virtual ICollection<ParkEntranceArea> ParkEntranceAreas { get; set; } = new List<ParkEntranceArea>();

    public virtual ICollection<ParkParkingspace> ParkParkingspaces { get; set; } = new List<ParkParkingspace>();
}
