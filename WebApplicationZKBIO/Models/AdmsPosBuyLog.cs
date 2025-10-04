using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AdmsPosBuyLog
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

    public double? Balance { get; set; }

    public string? CardNo { get; set; }

    public string? CardRecId { get; set; }

    public string? MealDate { get; set; }

    public string? MealType { get; set; }

    public string? OpId { get; set; }

    public double? PosMoney { get; set; }

    public string? PosTime { get; set; }

    public string? RecNo { get; set; }

    public string? Sn { get; set; }

    public string? State { get; set; }

    public string? SysId { get; set; }
}
