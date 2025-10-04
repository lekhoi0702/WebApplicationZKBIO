using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkDevice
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

    public string? AlgorithmVersion { get; set; }

    public short? Avoption { get; set; }

    public string? DeviceAlias { get; set; }

    public short? DeviceType { get; set; }

    public short? DisplayType { get; set; }

    public string? FirmVersion { get; set; }

    public string? IpAddress { get; set; }

    public short? LprDeviceType { get; set; }

    public string? MacAddress { get; set; }

    public string? Name { get; set; }

    public string? P2p { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? Password { get; set; }

    public int? Port { get; set; }

    public short? Priorities { get; set; }

    public string? Protype { get; set; }

    public string? RtspUrl { get; set; }

    public string? SdkVersion { get; set; }

    public string? Sn { get; set; }

    public short? Status { get; set; }

    public string? Username { get; set; }

    public string? Vendorstype { get; set; }

    public string? ChannelId { get; set; }

    public virtual ParkChannel? Channel { get; set; }

    public virtual ICollection<ParkDeviceOption> ParkDeviceOptions { get; set; } = new List<ParkDeviceOption>();

    public virtual ICollection<ParkDisplayDevice> ParkDisplayDevices { get; set; } = new List<ParkDisplayDevice>();
}
