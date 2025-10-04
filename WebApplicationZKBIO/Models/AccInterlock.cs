using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccInterlock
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

    public short? InterlockRule { get; set; }

    public short? LockRule { get; set; }

    public string? Name { get; set; }

    public string DevId { get; set; } = null!;

    public string? TriggerGroup1 { get; set; }

    public string? TriggerGroup2 { get; set; }

    public virtual AccDevice Dev { get; set; } = null!;

    public virtual AccTriggergroup? TriggerGroup1Navigation { get; set; }

    public virtual AccTriggergroup? TriggerGroup2Navigation { get; set; }
}
