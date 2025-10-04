using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccReader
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

    public short? CommAddress { get; set; }

    public short? CommType { get; set; }

    public string? ExtDevId { get; set; }

    public string? FwVersion { get; set; }

    public string? Ip { get; set; }

    public string? Mac { get; set; }

    public string? Multicast { get; set; }

    public string Name { get; set; } = null!;

    public short? OfflineRefuse { get; set; }

    public short? Port { get; set; }

    public bool? ReaderEncrypt { get; set; }

    public short ReaderNo { get; set; }

    public short ReaderState { get; set; }

    public short? Rs485ProtocolType { get; set; }

    public short? SerialPort { get; set; }

    public string? Sn { get; set; }

    public short? UserLockFun { get; set; }

    public string? WgInputfmtId { get; set; }

    public short? WgReversed { get; set; }

    public string? DoorId { get; set; }

    public virtual ICollection<AccReaderOption> AccReaderOptions { get; set; } = new List<AccReaderOption>();

    public virtual AccDoor? Door { get; set; }
}
