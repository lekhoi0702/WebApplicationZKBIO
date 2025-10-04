using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkParkingLot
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

    public string? Address { get; set; }

    public string? AuthAreaId { get; set; }

    public string? Binding { get; set; }

    public string? ContactName { get; set; }

    public string? ContactPhone { get; set; }

    public string? AuthDeptId { get; set; }

    public bool? InitFlag { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? Name { get; set; }

    public string ParkCode { get; set; } = null!;

    public int? ParkType { get; set; }

    public short? Status { get; set; }
}
