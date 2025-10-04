using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkRecordoutSide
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

    public string? CarNumber { get; set; }

    public string? CardNumber { get; set; }

    public string? ChannelOutId { get; set; }

    public short? ChannelState { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string? DutyId { get; set; }

    public string? DutyName { get; set; }

    public short? EventType { get; set; }

    public string? ParkingAreaId { get; set; }

    public string? ParkingAreaName { get; set; }

    public string? PhotoPathOut { get; set; }

    public int? RecordoutLogid { get; set; }

    public string? ReleaseReasonId { get; set; }

    public string? SourceDevip { get; set; }

    public string? UserName { get; set; }

    public string? CarTypeId { get; set; }

    public virtual ParkCarType? CarType { get; set; }
}
