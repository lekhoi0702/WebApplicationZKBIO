using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AdmsAuthDevice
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

    public string? AccSupportFunList { get; set; }

    public bool AuthFlag { get; set; }

    public string? DeviceName { get; set; }

    public string? DeviceSecret { get; set; }

    public string? DeviceType { get; set; }

    public string? Dns { get; set; }

    public string? DnsFunOn { get; set; }

    public string? ExParam { get; set; }

    public string? Gateway { get; set; }

    public string Ip { get; set; } = null!;

    public string? IsSupportSsl { get; set; }

    public string? MacAddress { get; set; }

    public string? MasterControlOn { get; set; }

    public string? ModeType { get; set; }

    public string? ProductId { get; set; }

    public string? ProductKey { get; set; }

    public string? Protype { get; set; }

    public string? Remark { get; set; }

    public string? ServerUrl { get; set; }

    public string? Sn { get; set; }

    public string? SubControlOn { get; set; }

    public string? SubnetMask { get; set; }

    public string? Ver { get; set; }
}
