using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccCombopenPerson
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

    public long? BusinessId { get; set; }

    public string Name { get; set; } = null!;

    public string? Remark { get; set; }

    public virtual ICollection<AccCombopenComb> AccCombopenCombs { get; set; } = new List<AccCombopenComb>();

    public virtual ICollection<AccPersonCombopenperson> AccPersonCombopenpeople { get; set; } = new List<AccPersonCombopenperson>();
}
