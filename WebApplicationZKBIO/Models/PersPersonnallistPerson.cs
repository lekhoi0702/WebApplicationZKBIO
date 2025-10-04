using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersPersonnallistPerson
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

    public string? Email { get; set; }

    public string? IdCard { get; set; }

    public string? LastName { get; set; }

    public string? LinkTbl { get; set; }

    public string? MobilePhone { get; set; }

    public DateTime? PersonBirthday { get; set; }

    public string? PersonGender { get; set; }

    public string? PersonId { get; set; }

    public string? PersonName { get; set; }

    public string? PersonPin { get; set; }

    public string? PersonnallistId { get; set; }

    public string? PositionName { get; set; }
}
