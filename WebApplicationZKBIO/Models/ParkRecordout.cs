using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkRecordout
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

    public string? CarTypeCode { get; set; }

    public string? CarTypeId { get; set; }

    public string? CarTypeName { get; set; }

    public string? CardNumber { get; set; }

    public string? ChannelOutId { get; set; }

    public string? ChannelOutName { get; set; }

    public short? ChannelState { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string? DutyId { get; set; }

    public string? DutyName { get; set; }

    public short? EventType { get; set; }

    public string? ParkEntranceAreaId { get; set; }

    public string? ParkEntranceAreaName { get; set; }

    public string? ParkPavilioId { get; set; }

    public string? ParkPavilioName { get; set; }

    public string? ParkingAreaId { get; set; }

    public string? ParkingAreaName { get; set; }

    public short? ParkingAreaType { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? ParkingLotinfName { get; set; }

    public string? PhotoPathIn { get; set; }

    public string? PhotoPathOut { get; set; }

    public string? PlateColor { get; set; }

    public string? RecordInId { get; set; }

    public int? RecordinLogId { get; set; }

    public string? RecordinLogIp { get; set; }

    public int? RecordoutLogid { get; set; }

    public string? ReleaseReason { get; set; }

    public string? ReleaseReasonId { get; set; }

    public string? SourceDevip { get; set; }

    public string? UserName { get; set; }

    public string? WorkRecordId { get; set; }
}
