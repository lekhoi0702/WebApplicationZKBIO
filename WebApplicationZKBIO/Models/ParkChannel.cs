using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkChannel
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

    public short? CardDeviceType { get; set; }

    public string? ChannelCode { get; set; }

    public string? EnableTicket { get; set; }

    public string? EndTime { get; set; }

    public short? LimitMode { get; set; }

    public short? MonthcarOpenType { get; set; }

    public string? Name { get; set; }

    public short? OpengageDeviceid { get; set; }

    public string? ParkingLotinfId { get; set; }

    public short? PictureCaptureMode { get; set; }

    public string? Port { get; set; }

    public string? RestrictVehicletype { get; set; }

    public string? StartTime { get; set; }

    public short? State { get; set; }

    public short? TempcarOpenType { get; set; }

    public string? PavilioId { get; set; }

    public virtual ICollection<ParkAccdoor> ParkAccdoors { get; set; } = new List<ParkAccdoor>();

    public virtual ICollection<ParkDevice> ParkDevices { get; set; } = new List<ParkDevice>();

    public virtual ICollection<ParkVidchannel> ParkVidchannels { get; set; } = new List<ParkVidchannel>();

    public virtual ParkPavilio? Pavilio { get; set; }
}
