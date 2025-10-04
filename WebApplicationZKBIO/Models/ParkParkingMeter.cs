using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkParkingMeter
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

    public double? AmountReceivable { get; set; }

    public string? CarNumber { get; set; }

    public string? UserName { get; set; }

    public string? CarTypeId { get; set; }

    public string? CarTypeName { get; set; }

    public DateTime? ChargeTime { get; set; }

    public short? ChargingType { get; set; }

    public double? DiscountAmount { get; set; }

    public string? DutyName { get; set; }

    public short? Isprint { get; set; }

    public int? MeterLogId { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? ParkingLotinfName { get; set; }

    public short? PaymentMethod { get; set; }

    public string? PhotoPathIn { get; set; }

    public string? PhotoPathOut { get; set; }

    public string? PrintingTicketsId { get; set; }

    public double? ReceiveAmount { get; set; }

    public string? RecordInId { get; set; }

    public DateTime? CheckInTime { get; set; }

    public string? RecordOutId { get; set; }

    public int? RecordoutLogid { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public double? ReliefAmount { get; set; }

    public string? SourceDevip { get; set; }

    public string? TicketRecordId { get; set; }
}
