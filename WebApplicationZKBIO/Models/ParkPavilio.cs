using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class ParkPavilio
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

    public short? ActivationState { get; set; }

    public short? ClientMode { get; set; }

    public short? CommunicationFlag { get; set; }

    public int? CustomDisplayPort { get; set; }

    public short? FingerVerificationflag { get; set; }

    public string? IpAddress { get; set; }

    public string? Name { get; set; }

    public short? OnechannelFlag { get; set; }

    public short? OpengagebyhandFlag { get; set; }

    public string? ParkingLotinfId { get; set; }

    public string? RegistrationCode { get; set; }

    public short? Replacement { get; set; }

    public short? ReviseCarnoIn { get; set; }

    public short? ReviseCarnoOut { get; set; }

    public short? TempcarQuickoutFlag { get; set; }

    public short? TemporaryCarFree { get; set; }

    public short? WidechannelFlag { get; set; }

    public string? EntranceAreaId { get; set; }

    public virtual ParkEntranceArea? EntranceArea { get; set; }

    public virtual ICollection<ParkChannel> ParkChannels { get; set; } = new List<ParkChannel>();

    public virtual ICollection<ParkShiftDefinition> ParkShiftDefinitions { get; set; } = new List<ParkShiftDefinition>();
}
