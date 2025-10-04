using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkVidchannel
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

    public short? Avoption { get; set; }

    public string? IpAddress { get; set; }

    public string? LoginName { get; set; }

    public string? LoginPwd { get; set; }

    public int? Port { get; set; }

    public short? Priorities { get; set; }

    public string? VidChannelid { get; set; }

    public string? VidChannelname { get; set; }

    public string? ChannelId { get; set; }

    public virtual ParkChannel? Channel { get; set; }
}
