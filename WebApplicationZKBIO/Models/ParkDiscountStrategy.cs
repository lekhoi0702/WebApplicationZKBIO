using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkDiscountStrategy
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

    public double? DeductibleAmount { get; set; }

    public short? DeductibleHours { get; set; }

    public double? DeductiblePercent { get; set; }

    public short? DiscountType { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<ParkShop> Shops { get; set; } = new List<ParkShop>();
}
