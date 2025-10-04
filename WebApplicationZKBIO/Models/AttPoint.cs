using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttPoint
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

    public string? AreaId { get; set; }

    public string? DeviceId { get; set; }

    public string? DeviceModule { get; set; }

    public string? DeviceSn { get; set; }

    public short? DoorNo { get; set; }

    public string? IpAddress { get; set; }

    public string? PointName { get; set; }

    public short? RecordType { get; set; }

    public short? Status { get; set; }
}
