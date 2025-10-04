using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class BaseMessage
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

    public string? BusinessCode { get; set; }

    public string? BusinessId { get; set; }

    public string? Content { get; set; }

    public DateTime? ExpireTime { get; set; }

    public string? ExtendJson { get; set; }

    public string? Href { get; set; }

    public string? HrefTitle { get; set; }

    public string? ReceiverId { get; set; }

    public DateTime? RemindTime { get; set; }

    public string? RemindType { get; set; }

    public int? SortNum { get; set; }

    public string? Status { get; set; }

    public string? Title { get; set; }

    public string? Type { get; set; }
}
