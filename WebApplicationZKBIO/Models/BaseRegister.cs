using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class BaseRegister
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

    public DateTime? AuthorizationTime { get; set; }

    public DateTime? AuthorizedValidtime { get; set; }

    public string? ClientName { get; set; }

    public string? ClientType { get; set; }

    public short? IsActivation { get; set; }

    public string RegistrationCode { get; set; } = null!;

    public string? RegistrationKey { get; set; }
}
