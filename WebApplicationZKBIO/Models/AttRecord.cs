using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttRecord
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

    public decimal? AbsentDays { get; set; }

    public int? AbsentMinute { get; set; }

    public decimal? ActualDays { get; set; }

    public int? ActualMinute { get; set; }

    public DateTime? AttDate { get; set; }

    public string? AttendanceStatus { get; set; }

    public string? CardStatus { get; set; }

    public int? CardValidCount { get; set; }

    public string? CardValidData { get; set; }

    public string? CrossDay { get; set; }

    public string? AuthDeptCode { get; set; }

    public string? AuthDeptId { get; set; }

    public string? AuthDeptName { get; set; }

    public string? EarlyCountData { get; set; }

    public int? EarlyCountTotal { get; set; }

    public string? EarlyMinuteData { get; set; }

    public int? EarlyMinuteTotal { get; set; }

    public int? ExceptionSchType { get; set; }

    public string? LateCountData { get; set; }

    public int? LateCountTotal { get; set; }

    public string? LateMinuteData { get; set; }

    public int? LateMinuteTotal { get; set; }

    public decimal? LeaveDays { get; set; }

    public string? LeaveDetails { get; set; }

    public int? LeaveMinute { get; set; }

    public decimal? OutDays { get; set; }

    public int? OutMinute { get; set; }

    public int? OvertimeHolidayMinute { get; set; }

    public int? OvertimeMinute { get; set; }

    public int? OvertimeRestMinute { get; set; }

    public int? OvertimeUsualMinute { get; set; }

    public string? PersPersonLastName { get; set; }

    public string? PersPersonName { get; set; }

    public string? PersPersonPin { get; set; }

    public string? Remark { get; set; }

    public string? ShiftName { get; set; }

    public string? ShiftNo { get; set; }

    public string? ShiftTimeData { get; set; }

    public decimal? ShouldDays { get; set; }

    public int? ShouldMinute { get; set; }

    public string? TimeslotName { get; set; }

    public decimal? TripDays { get; set; }

    public int? TripMinute { get; set; }

    public decimal? ValidDays { get; set; }

    public int? ValidMinute { get; set; }

    public string? Week { get; set; }
}
