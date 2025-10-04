using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttTransaction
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

    public string? AuthAreaId { get; set; }

    public string? AuthAreaName { get; set; }

    public string? AuthAreaNo { get; set; }

    public string? AttDate { get; set; }

    public DateTime? AttDatetime { get; set; }

    public string? AttPhotoUrl { get; set; }

    public string? AttPlace { get; set; }

    public string? AttState { get; set; }

    public string? AttTime { get; set; }

    public string? AttVerify { get; set; }

    public string? AuthDeptCode { get; set; }

    public string? AuthDeptId { get; set; }

    public string? AuthDeptName { get; set; }

    public string? DeviceId { get; set; }

    public string? DeviceName { get; set; }

    public string? DeviceSn { get; set; }

    public short? DoorNo { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? Mark { get; set; }

    public string? MaskFlag { get; set; }

    public string? PersPersonLastName { get; set; }

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public string? Temperature { get; set; }
}
