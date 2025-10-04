using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccDevice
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

    public short AcpanelType { get; set; }

    public string DevAlias { get; set; } = null!;

    public string? AuthAreaId { get; set; }

    public int? Baudrate { get; set; }

    public long? BusinessId { get; set; }

    public short? ComAddress { get; set; }

    public short? ComPort { get; set; }

    public string? CommPwd { get; set; }

    public short CommType { get; set; }

    public string? DeviceName { get; set; }

    public bool Enabled { get; set; }

    public bool? FourToTwo { get; set; }

    public string? FwVersion { get; set; }

    public string? Gateway { get; set; }

    public short? IconType { get; set; }

    public string? IpAddress { get; set; }

    public int? IpPort { get; set; }

    public bool IsRegistrationdevice { get; set; }

    public string? MacAddress { get; set; }

    public short MachineType { get; set; }

    public string Sn { get; set; } = null!;

    public string? SubnetMask { get; set; }

    public string? TimeZone { get; set; }

    public string? WgReaderId { get; set; }

    public string? DstimeId { get; set; }

    public string? ParentId { get; set; }

    public virtual ICollection<AccAntipassback> AccAntipassbacks { get; set; } = new List<AccAntipassback>();

    public virtual ICollection<AccAuxin> AccAuxins { get; set; } = new List<AccAuxin>();

    public virtual ICollection<AccAuxout> AccAuxouts { get; set; } = new List<AccAuxout>();

    public virtual ICollection<AccDeviceEvent> AccDeviceEvents { get; set; } = new List<AccDeviceEvent>();

    public virtual ICollection<AccDeviceOption> AccDeviceOptions { get; set; } = new List<AccDeviceOption>();

    public virtual ICollection<AccDeviceVerifymode> AccDeviceVerifymodes { get; set; } = new List<AccDeviceVerifymode>();

    public virtual ICollection<AccDoor> AccDoors { get; set; } = new List<AccDoor>();

    public virtual ICollection<AccInterlock> AccInterlocks { get; set; } = new List<AccInterlock>();

    public virtual ICollection<AccLinkageIndex> AccLinkageIndices { get; set; } = new List<AccLinkageIndex>();

    public virtual ICollection<AccLinkage> AccLinkages { get; set; } = new List<AccLinkage>();

    public virtual AccDstime? Dstime { get; set; }

    public virtual ICollection<AccDevice> InverseParent { get; set; } = new List<AccDevice>();

    public virtual AccDevice? Parent { get; set; }
}
