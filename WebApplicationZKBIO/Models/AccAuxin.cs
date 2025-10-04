using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccAuxin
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

    public short AuxNo { get; set; }

    public bool? Disable { get; set; }

    public string? ExtDevId { get; set; }

    public string? InputMode { get; set; }

    public string? InputType { get; set; }

    public string Name { get; set; } = null!;

    public string PrinterNumber { get; set; } = null!;

    public string? Remark { get; set; }

    public string? SupervisedResistor { get; set; }

    public string? TimesegId { get; set; }

    public string? DevId { get; set; }

    public virtual AccDevice? Dev { get; set; }
}
