using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccDoor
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

    public short ActionInterval { get; set; }

    public string? ActiveTimesegId { get; set; }

    public string? AllowSuaccessLock { get; set; }

    public bool BackLock { get; set; }

    public short? CombopenInterval { get; set; }

    public short? DelayOpenTime { get; set; }

    public short DoorNo { get; set; }

    public string? DoorPwd { get; set; }

    public short DoorSensorStatus { get; set; }

    public bool? Enabled { get; set; }

    public short? ExtDelayDrivertime { get; set; }

    public string? ExtDevId { get; set; }

    public string? ForcePwd { get; set; }

    public short? HostStatus { get; set; }

    public short? InApbDuration { get; set; }

    public bool? IsDisableAudio { get; set; }

    public short? LatchDoorType { get; set; }

    public short? LatchTimeOut { get; set; }

    public string? LatchTimesegId { get; set; }

    public short LockDelay { get; set; }

    public string Name { get; set; } = null!;

    public string? PassmodeTimesegId { get; set; }

    public short? ReaderType { get; set; }

    public string? RexButtonType { get; set; }

    public string? SexInputMode { get; set; }

    public string? SexSupervisedResistor { get; set; }

    public string? SenInputMode { get; set; }

    public string? SenSupervisedResistor { get; set; }

    public short? SensorDelay { get; set; }

    public short? SlaveStatus { get; set; }

    public string? SupperPwd { get; set; }

    public short VerifyMode { get; set; }

    public string? WgInputId { get; set; }

    public short? WgInputType { get; set; }

    public string? WgOutputId { get; set; }

    public short? WgOutputType { get; set; }

    public short? WgReversed { get; set; }

    public string? DevId { get; set; }

    public virtual ICollection<AccCombopenDoor> AccCombopenDoors { get; set; } = new List<AccCombopenDoor>();

    public virtual ICollection<AccDoorVerifymoderule> AccDoorVerifymoderules { get; set; } = new List<AccDoorVerifymoderule>();

    public virtual ICollection<AccFirstopen> AccFirstopens { get; set; } = new List<AccFirstopen>();

    public virtual ICollection<AccLevelDoor> AccLevelDoors { get; set; } = new List<AccLevelDoor>();

    public virtual ICollection<AccReader> AccReaders { get; set; } = new List<AccReader>();

    public virtual AccDevice? Dev { get; set; }
}
