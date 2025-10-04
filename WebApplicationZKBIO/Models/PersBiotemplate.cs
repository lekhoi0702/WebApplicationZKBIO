using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersBiotemplate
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

    public short? BioType { get; set; }

    public bool? Duress { get; set; }

    public string? PersonId { get; set; }

    public string? PersonPin { get; set; }

    public string? Template { get; set; }

    public short? TemplateNo { get; set; }

    public short? TemplateNoIndex { get; set; }

    public short? ValidType { get; set; }

    public string? Version { get; set; }

    public virtual PersPerson? Person { get; set; }
}
