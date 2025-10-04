using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersCard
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

    public string? BussinessId { get; set; }

    public string CardNo { get; set; } = null!;

    public short? CardOpType { get; set; }

    public short CardState { get; set; }

    public short CardType { get; set; }

    public DateTime? EndTime { get; set; }

    public string? IsFrom { get; set; }

    public DateTime IssueTime { get; set; }

    public string? LogicalCardNo { get; set; }

    public string PersonId { get; set; } = null!;

    public string PersonPin { get; set; } = null!;

    public DateTime? StartTime { get; set; }
}
