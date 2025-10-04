using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkLevelRecord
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

    public string? CarNumberId { get; set; }

    public string? CartypeId { get; set; }

    public string? CartypeName { get; set; }

    public string? CardId { get; set; }

    public string? CardNumber { get; set; }

    public double? Debt { get; set; }

    public DateTime? EndTime { get; set; }

    public string? EntranceareasName { get; set; }

    public short? OperateType { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? ParkingspaceName { get; set; }

    public string? PersonId { get; set; }

    public string? PersonName { get; set; }

    public DateTime? StartTime { get; set; }
}
