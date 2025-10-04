using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkTempBilling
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

    public short? EventType { get; set; }

    public string? License { get; set; }

    public string? ParkChannelId { get; set; }

    public string? ParkingMeterId { get; set; }

    public short? PaymentMethod { get; set; }

    public double? ReceiveAmount { get; set; }

    public string? RecordinId { get; set; }

    public short? Status { get; set; }
}
