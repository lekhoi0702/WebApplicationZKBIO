using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class SystemClientInfo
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

    public string? City { get; set; }

    public string? Contacts { get; set; }

    public string? CountryName { get; set; }

    public string? DatabaseVersion { get; set; }

    public string? Email { get; set; }

    public string? Industry { get; set; }

    public string? LicenseId { get; set; }

    public string? CompanyName { get; set; }

    public string? Persons { get; set; }

    public string? ProductsSuppliers { get; set; }

    public string? Realmobile { get; set; }

    public string? RealPhone { get; set; }

    public string? SystemVersion { get; set; }
}
