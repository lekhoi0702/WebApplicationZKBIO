using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersPerson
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

    public bool? AppAuthorization { get; set; }

    public DateTime? Birthday { get; set; }

    public string? CarPlate { get; set; }

    public string AuthDeptId { get; set; } = null!;

    public string? Email { get; set; }

    public bool? EnabledCredential { get; set; }

    public short? ExceptionFlag { get; set; }

    public bool? ExistsMobileUser { get; set; }

    public string? Gender { get; set; }

    public DateTime? HireDate { get; set; }

    public string? IdCard { get; set; }

    public string? IdCardPhysicalNo { get; set; }

    public string? IsFrom { get; set; }

    public bool? IsSendmail { get; set; }

    public string? LastName { get; set; }

    public string? MobilePhone { get; set; }

    public string? Name { get; set; }

    public string? NameSpell { get; set; }

    public long? NumberPin { get; set; }

    public int? PersLoginLimit { get; set; }

    public string? PersonPwd { get; set; }

    public short? PersonType { get; set; }

    public string? PhotoPath { get; set; }

    public string Pin { get; set; } = null!;

    public bool? PinLetter { get; set; }

    public string? SelfPwd { get; set; }

    public bool? SendApp { get; set; }

    public bool? SendSms { get; set; }

    public bool? SendWhatsapp { get; set; }

    public string? Ssn { get; set; }

    public short? Status { get; set; }

    public string? WhatsappMobileno { get; set; }

    public string? PositionId { get; set; }

    public virtual ICollection<PersBiotemplate> PersBiotemplates { get; set; } = new List<PersBiotemplate>();

    public virtual ICollection<PersCertificate> PersCertificates { get; set; } = new List<PersCertificate>();

    public virtual ICollection<PersPersonchange> PersPersonchanges { get; set; } = new List<PersPersonchange>();

    public virtual PersPosition? Position { get; set; }
}
