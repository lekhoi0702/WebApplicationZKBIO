using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class PersTempPerson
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

    public string? AccLevelIds { get; set; }

    public DateTime? Birthday { get; set; }

    public string? CardNos { get; set; }

    public string? CertNumber { get; set; }

    public string? CertType { get; set; }

    public string? CompanyName { get; set; }

    public string? CropPhotoPath { get; set; }

    public string? AuthDeptId { get; set; }

    public string? DevicePwd { get; set; }

    public string? Email { get; set; }

    public bool? ExistsMobileUser { get; set; }

    public string? FamilyAddress { get; set; }

    public string? Gender { get; set; }

    public DateTime? HireDate { get; set; }

    public string? IsFrom { get; set; }

    public string? LastName { get; set; }

    public string? MobilePhone { get; set; }

    public string? Name { get; set; }

    public string? PersonPwd { get; set; }

    public string? PhotoPath { get; set; }

    public string? Pin { get; set; }

    public string? PositionCode { get; set; }

    public short? Status { get; set; }
}
