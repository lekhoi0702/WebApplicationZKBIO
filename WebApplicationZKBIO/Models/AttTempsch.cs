using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttTempsch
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

    public short? AttendanceMode { get; set; }

    public string? AuthDeptId { get; set; }

    public DateTime? EndDate { get; set; }

    public string? GroupId { get; set; }

    public short? OvertimeMode { get; set; }

    public short? OvertimeRemark { get; set; }

    public string? PersPersonId { get; set; }

    public string? PersPersonPin { get; set; }

    public short? ScheduleType { get; set; }

    public DateTime? StartDate { get; set; }

    public short? TempType { get; set; }

    public string? ShiftWorktype { get; set; }

    public virtual ICollection<AttTimeslot> Timeslots { get; set; } = new List<AttTimeslot>();
}
