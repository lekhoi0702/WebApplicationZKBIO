using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class BasePrintParam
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

    public string? Align { get; set; }

    public string? Cell { get; set; }

    public string? Color { get; set; }

    public string? Direction { get; set; }

    public string? FontFamily { get; set; }

    public string? FontSize { get; set; }

    public string? Height { get; set; }

    public string? LeftPoint { get; set; }

    public string? PrintType { get; set; }

    public string? PrintValue { get; set; }

    public string? Style { get; set; }

    public string? TopPoint { get; set; }

    public string? Width { get; set; }

    public string? TemplateId { get; set; }

    public virtual BasePrintTemplate? Template { get; set; }
}
