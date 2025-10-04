using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkCarType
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

    public string? Code { get; set; }

    public short? ColorStatus { get; set; }

    public bool? InitFlag { get; set; }

    public string? Name { get; set; }

    public string? PlateColor { get; set; }

    public string? Remark { get; set; }

    public short? Status { get; set; }

    public short? Type { get; set; }

    public virtual ICollection<ParkAuthorize> ParkAuthorizes { get; set; } = new List<ParkAuthorize>();

    public virtual ICollection<ParkFixedCharge> ParkFixedCharges { get; set; } = new List<ParkFixedCharge>();

    public virtual ICollection<ParkOvertimeChargeExtend> ParkOvertimeChargeExtends { get; set; } = new List<ParkOvertimeChargeExtend>();

    public virtual ICollection<ParkRecordin> ParkRecordins { get; set; } = new List<ParkRecordin>();

    public virtual ICollection<ParkRecordoutSide> ParkRecordoutSides { get; set; } = new List<ParkRecordoutSide>();

    public virtual ICollection<ParkTemporaryCharge> ParkTemporaryCharges { get; set; } = new List<ParkTemporaryCharge>();
}
