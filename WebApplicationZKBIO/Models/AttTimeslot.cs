using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AttTimeslot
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

    public int? AdvanceWorkMinutes { get; set; }

    public int? AfterOffWorkMinutes { get; set; }

    public int? AfterToWorkMinutes { get; set; }

    public int? AfterWorkOvertimeMinutes { get; set; }

    public short? AllowEarlyMinutes { get; set; }

    public short? AllowLateMinutes { get; set; }

    public int? BeforeOffWorkMinutes { get; set; }

    public int? BeforeToWorkMinutes { get; set; }

    public int? BeforeWorkOvertimeMinutes { get; set; }

    public int? DelayedWorkMinutes { get; set; }

    public string? ElasticCal { get; set; }

    public string? EnableFlexibleWork { get; set; }

    public string? EnableWorkingHours { get; set; }

    public string? EndSegmentTime { get; set; }

    public string? EndSignInTime { get; set; }

    public string? EndSignOffTime { get; set; }

    public short? InterSegmentDeduction { get; set; }

    public bool? IsAdvanceCountOvertime { get; set; }

    public bool? IsCountOvertime { get; set; }

    public bool? IsDelayCountOvertime { get; set; }

    public bool? IsMustSignIn { get; set; }

    public bool? IsMustSignOff { get; set; }

    public bool? IsPostponeCountOvertime { get; set; }

    public bool? IsSegmentDeduction { get; set; }

    public string? MarkWorkingDays { get; set; }

    public int? MaxAfterOvertimeMinutes { get; set; }

    public int? MaxBeforeOvertimeMinutes { get; set; }

    public int? MinAfterOvertimeMinutes { get; set; }

    public int? MinBeforeOvertimeMinutes { get; set; }

    public string? OffWorkTime { get; set; }

    public string? PeriodName { get; set; }

    public string? PeriodNo { get; set; }

    public short? PeriodType { get; set; }

    public string? SignInAdvanceTime { get; set; }

    public string? SignOutPosponeTime { get; set; }

    public string? StartOvertime { get; set; }

    public string? StartSegmentTime { get; set; }

    public string? StartSignInTime { get; set; }

    public string? StartSignOffTime { get; set; }

    public string? ToWorkTime { get; set; }

    public short? WorkingHours { get; set; }

    public virtual ICollection<AttBreakTime> Breaktimes { get; set; } = new List<AttBreakTime>();

    public virtual ICollection<AttShift> Shifts { get; set; } = new List<AttShift>();

    public virtual ICollection<AttTempsch> Tempsches { get; set; } = new List<AttTempsch>();
}
