using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkBlackWhite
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

    public DateTime? EndTime { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? SourceType { get; set; }

    public DateTime? StratTime { get; set; }

    public short? State { get; set; }
}
