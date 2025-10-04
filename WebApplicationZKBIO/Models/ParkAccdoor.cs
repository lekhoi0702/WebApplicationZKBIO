using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkAccdoor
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

    public string? DeviceAlias { get; set; }

    public string? DeviceId { get; set; }

    public short? DeviceType { get; set; }

    public string? DoorId { get; set; }

    public string? DoorName { get; set; }

    public string? Name { get; set; }

    public string? Remark { get; set; }

    public short? Status { get; set; }

    public string? ChannelId { get; set; }

    public virtual ParkChannel? Channel { get; set; }
}
