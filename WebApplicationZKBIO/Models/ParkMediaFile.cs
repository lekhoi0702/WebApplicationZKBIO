using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkMediaFile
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

    public short? Background { get; set; }

    public string? FileCheck { get; set; }

    public string? FilePath { get; set; }

    public string? FileSize { get; set; }

    public string? FileSuffix { get; set; }

    public string? FileType { get; set; }

    public string? Name { get; set; }

    public int? SortNo { get; set; }

    public short? Status { get; set; }
}
