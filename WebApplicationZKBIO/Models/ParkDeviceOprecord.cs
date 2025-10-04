using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkDeviceOprecord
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

    public string? DevIpaddress { get; set; }

    public string? DevName { get; set; }

    public string? OpIds { get; set; }

    public string? OpNames { get; set; }

    public int? OpRet { get; set; }

    public string? OpRetName { get; set; }

    public DateTime? OpTime { get; set; }

    public string? OpType { get; set; }

    public string? OpTypeName { get; set; }
}
