using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AdmsDevice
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

    public string DevAlias { get; set; } = null!;

    public int? Baudrate { get; set; }

    public short? ComAddress { get; set; }

    public short? ComPort { get; set; }

    public string? CommPwd { get; set; }

    public short CommType { get; set; }

    public string? DeviceName { get; set; }

    public bool Enabled { get; set; }

    public string? FwVersion { get; set; }

    public string? Gateway { get; set; }

    public string? IpAddress { get; set; }

    public int? IpPort { get; set; }

    public string? Module { get; set; }

    public string? PushVersion { get; set; }

    public string? Sn { get; set; }

    public string? SubnetMask { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<AdmsDeviceOption> AdmsDeviceOptions { get; set; } = new List<AdmsDeviceOption>();

    public virtual ICollection<AdmsDevice> InverseParent { get; set; } = new List<AdmsDevice>();

    public virtual AdmsDevice? Parent { get; set; }
}
