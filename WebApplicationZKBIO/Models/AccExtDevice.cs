using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccExtDevice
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

    public string Alias { get; set; } = null!;

    public short? AperioMacaddrMode { get; set; }

    public short? CommAddress { get; set; }

    public string? DevId { get; set; }

    public short? DevProtocolType { get; set; }

    public short? ExtBoardNo { get; set; }

    public short ExtBoardType { get; set; }

    public string? FwVersion { get; set; }

    public string? ParentId { get; set; }

    public short? SerialPort { get; set; }

    public string? Sn { get; set; }
}
