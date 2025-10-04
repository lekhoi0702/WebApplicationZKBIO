using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccCombopenComb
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

    public short OpenerNumber { get; set; }

    public short Sort { get; set; }

    public string CombopenDoorId { get; set; } = null!;

    public string CombopenPersonId { get; set; } = null!;

    public virtual AccCombopenDoor CombopenDoor { get; set; } = null!;

    public virtual AccCombopenPerson CombopenPerson { get; set; } = null!;
}
