using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccGloballinkageMedium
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

    public string? BaseMediaFileId { get; set; }

    public string MediaContent { get; set; } = null!;

    public short MediaType { get; set; }

    public string LinkageId { get; set; } = null!;

    public virtual AccGloballinkage Linkage { get; set; } = null!;
}
