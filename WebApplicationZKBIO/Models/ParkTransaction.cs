using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkTransaction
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

    public string? ChannelName { get; set; }

    public string? Description { get; set; }

    public string? EventId { get; set; }

    public string? EventType { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? ParkingLotinfName { get; set; }

    public string? PavilioName { get; set; }

    public string? PhotoPath { get; set; }

    public int? RecordLogId { get; set; }

    public string? SourceDevIp { get; set; }
}
