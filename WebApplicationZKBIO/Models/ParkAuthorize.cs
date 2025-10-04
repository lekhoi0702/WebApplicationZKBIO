using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkAuthorize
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

    public double? Debt { get; set; }

    public DateTime? EndTime { get; set; }

    public string? SourceType { get; set; }

    public DateTime? StartTime { get; set; }

    public short? Status { get; set; }

    public string? CarNumberId { get; set; }

    public string? CarTypeId { get; set; }

    public string? FixedChargeId { get; set; }

    public string? ParkingspaceId { get; set; }

    public string? ParkPersonId { get; set; }

    public virtual ParkCarNumber? CarNumber { get; set; }

    public virtual ParkCarType? CarType { get; set; }

    public virtual ParkFixedCharge? FixedCharge { get; set; }

    public virtual ParkPerson? ParkPerson { get; set; }

    public virtual ParkParkingspace? Parkingspace { get; set; }

    public virtual ICollection<ParkEntranceArea> EntranceAreas { get; set; } = new List<ParkEntranceArea>();
}
