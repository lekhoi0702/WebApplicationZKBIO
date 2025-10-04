using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersIdentityCardInfo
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

    public DateTime? Birthday { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Gender { get; set; }

    public string? IdCard { get; set; }

    public string? IssuedOrgan { get; set; }

    public string? Name { get; set; }

    public string? Nation { get; set; }

    public string? PhotoPath { get; set; }

    public string? PhysicalNo { get; set; }

    public DateTime? StartDate { get; set; }

    public string? Template1 { get; set; }

    public string? Template2 { get; set; }
}
