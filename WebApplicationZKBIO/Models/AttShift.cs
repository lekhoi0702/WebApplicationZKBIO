using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttShift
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

    public bool? IsShiftWithinMonth { get; set; }

    public short? OvertimeMode { get; set; }

    public short? OvertimeSign { get; set; }

    public short? PeriodNumber { get; set; }

    public string? PeriodStartMode { get; set; }

    public short? PeriodicUnit { get; set; }

    public string? ShiftColor { get; set; }

    public string? ShiftName { get; set; }

    public string? ShiftNo { get; set; }

    public short? ShiftType { get; set; }

    public DateTime? StartDate { get; set; }

    public string? TimeSlotDetailIds { get; set; }

    public string? ShiftWorktype { get; set; }

    public virtual ICollection<AttCyclesch> Cyclesches { get; set; } = new List<AttCyclesch>();

    public virtual ICollection<AttDeptsch> Deptsches { get; set; } = new List<AttDeptsch>();

    public virtual ICollection<AttGroupsch> Groupsches { get; set; } = new List<AttGroupsch>();

    public virtual ICollection<AttPersonsch> Personsches { get; set; } = new List<AttPersonsch>();

    public virtual ICollection<AttTimeslot> Timeslots { get; set; } = new List<AttTimeslot>();
}
