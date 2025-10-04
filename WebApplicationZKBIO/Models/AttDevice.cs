using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttDevice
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

    public string? AuthAreaId { get; set; }

    public short? CmdCount { get; set; }

    public int? CommPort { get; set; }

    public string? DataDownFlag { get; set; }

    public string? DevModel { get; set; }

    public string? DevName { get; set; }

    public string? DevSn { get; set; }

    public short? DevStatus { get; set; }

    public int? FaceCount { get; set; }

    public string? FaceVersion { get; set; }

    public int? FpCount { get; set; }

    public string? FpVersion { get; set; }

    public string? FwVersion { get; set; }

    public string? IpAddress { get; set; }

    public bool? IsRegDevice { get; set; }

    public int? PersonCount { get; set; }

    public string? Protocol { get; set; }

    public string? PushCommkey { get; set; }

    public bool? RealTime { get; set; }

    public int? RecordCount { get; set; }

    public short? SearchInterval { get; set; }

    public bool? Status { get; set; }

    public string? TimeZone { get; set; }

    public short? TransInterval { get; set; }

    public string? TransTimes { get; set; }

    public string? UpdateFlag { get; set; }

    public virtual ICollection<AttDeviceOption> AttDeviceOptions { get; set; } = new List<AttDeviceOption>();
}
