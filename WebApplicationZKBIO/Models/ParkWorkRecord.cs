using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkWorkRecord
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

    public string? AuthUserId { get; set; }

    public string? AuthUserName { get; set; }

    public DateTime? EndTime { get; set; }

    public short? HandoverState { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? PavilioId { get; set; }

    public string? PavilioName { get; set; }

    public string? Remark { get; set; }

    public string? ShiftDefinitionId { get; set; }

    public string? ShiftDefinitionName { get; set; }

    public DateTime? StartTime { get; set; }
}
