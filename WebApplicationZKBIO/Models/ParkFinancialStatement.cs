using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkFinancialStatement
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

    public double? ConfirmMoney { get; set; }

    public string? ConfirmUserName { get; set; }

    public string? ConfirmUserid { get; set; }

    public DateTime? Opttime { get; set; }

    public string? Remark { get; set; }

    public string? ChangeShiftsId { get; set; }

    public virtual ParkChangeShift? ChangeShifts { get; set; }
}
