using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttClass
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

    public DateTime? AdjustDate { get; set; }

    public string? AuthAdjustdeptId { get; set; }

    public string? PersAdjustpersonId { get; set; }

    public string? PersAdjustpersonPin { get; set; }

    public short? AdjustType { get; set; }

    public string? BusinessKey { get; set; }

    public string? FlowStatus { get; set; }

    public string? Remark { get; set; }

    public DateTime? SwapDate { get; set; }

    public string? AuthSwapdeptId { get; set; }

    public string? PersSwappersonId { get; set; }

    public string? PersSwappersonPin { get; set; }

    public string? SwapshiftId { get; set; }
}
