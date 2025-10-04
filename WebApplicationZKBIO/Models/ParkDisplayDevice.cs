using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkDisplayDevice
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

    public string? FontSize { get; set; }

    public string? IpAddress { get; set; }

    public int? LcdBright { get; set; }

    public string? LineType { get; set; }

    public string? Name { get; set; }

    public int? Port { get; set; }

    public int? ScreenHeight { get; set; }

    public int? ScreenWidth { get; set; }

    public int? Volume { get; set; }

    public string? ParkDeviceId { get; set; }

    public string? ParkParkingAreaId { get; set; }

    public virtual ParkDevice? ParkDevice { get; set; }

    public virtual ParkParkingArea? ParkParkingArea { get; set; }
}
