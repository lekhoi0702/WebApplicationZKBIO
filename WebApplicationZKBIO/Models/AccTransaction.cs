using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccTransaction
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

    public string? AccZone { get; set; }

    public string? AccZoneCode { get; set; }

    public string? AreaName { get; set; }

    public string? CapturePhotoPath { get; set; }

    public string? CardNo { get; set; }

    public string? DeptCode { get; set; }

    public string? DeptName { get; set; }

    public string? Description { get; set; }

    public string? DevAlias { get; set; }

    public string? DevId { get; set; }

    public string? DevSn { get; set; }

    public short? EventAddr { get; set; }

    public string? EventName { get; set; }

    public short EventNo { get; set; }

    public string? EventPointId { get; set; }

    public string? EventPointName { get; set; }

    public short? EventPointType { get; set; }

    public short? EventPriority { get; set; }

    public DateTime EventTime { get; set; }

    public string? LastName { get; set; }

    public int? LogId { get; set; }

    public string? MaskFlag { get; set; }

    public string? Name { get; set; }

    public string? Pin { get; set; }

    public string? ReaderName { get; set; }

    public short? ReaderState { get; set; }

    public string? Temperature { get; set; }

    public short? TriggerCond { get; set; }

    public string? UniqueKey { get; set; }

    public string? VerifyModeName { get; set; }

    public short? VerifyModeNo { get; set; }

    public string? VidLinkageHandle { get; set; }
}
