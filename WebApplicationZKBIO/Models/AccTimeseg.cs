using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccTimeseg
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

    public DateTime? EndTime { get; set; }

    public string? FridayEnd1 { get; set; }

    public string? FridayEnd2 { get; set; }

    public string? FridayEnd3 { get; set; }

    public string? FridayStart1 { get; set; }

    public string? FridayStart2 { get; set; }

    public string? FridayStart3 { get; set; }

    public string? Holidaytype1End1 { get; set; }

    public string? Holidaytype1End2 { get; set; }

    public string? Holidaytype1End3 { get; set; }

    public string? Holidaytype1Start1 { get; set; }

    public string? Holidaytype1Start2 { get; set; }

    public string? Holidaytype1Start3 { get; set; }

    public string? Holidaytype2End1 { get; set; }

    public string? Holidaytype2End2 { get; set; }

    public string? Holidaytype2End3 { get; set; }

    public string? Holidaytype2Start1 { get; set; }

    public string? Holidaytype2Start2 { get; set; }

    public string? Holidaytype2Start3 { get; set; }

    public string? Holidaytype3End1 { get; set; }

    public string? Holidaytype3End2 { get; set; }

    public string? Holidaytype3End3 { get; set; }

    public string? Holidaytype3Start1 { get; set; }

    public string? Holidaytype3Start2 { get; set; }

    public string? Holidaytype3Start3 { get; set; }

    public bool? InitFlag { get; set; }

    public string? MondayEnd1 { get; set; }

    public string? MondayEnd2 { get; set; }

    public string? MondayEnd3 { get; set; }

    public string? MondayStart1 { get; set; }

    public string? MondayStart2 { get; set; }

    public string? MondayStart3 { get; set; }

    public string? Name { get; set; }

    public string? Remark { get; set; }

    public string? SaturdayEnd1 { get; set; }

    public string? SaturdayEnd2 { get; set; }

    public string? SaturdayEnd3 { get; set; }

    public string? SaturdayStart1 { get; set; }

    public string? SaturdayStart2 { get; set; }

    public string? SaturdayStart3 { get; set; }

    public DateTime? StartTime { get; set; }

    public string? SundayEnd1 { get; set; }

    public string? SundayEnd2 { get; set; }

    public string? SundayEnd3 { get; set; }

    public string? SundayStart1 { get; set; }

    public string? SundayStart2 { get; set; }

    public string? SundayStart3 { get; set; }

    public string? ThursdayEnd1 { get; set; }

    public string? ThursdayEnd2 { get; set; }

    public string? ThursdayEnd3 { get; set; }

    public string? ThursdayStart1 { get; set; }

    public string? ThursdayStart2 { get; set; }

    public string? ThursdayStart3 { get; set; }

    public string? TuesdayEnd1 { get; set; }

    public string? TuesdayEnd2 { get; set; }

    public string? TuesdayEnd3 { get; set; }

    public string? TuesdayStart1 { get; set; }

    public string? TuesdayStart2 { get; set; }

    public string? TuesdayStart3 { get; set; }

    public string? WednesdayEnd1 { get; set; }

    public string? WednesdayEnd2 { get; set; }

    public string? WednesdayEnd3 { get; set; }

    public string? WednesdayStart1 { get; set; }

    public string? WednesdayStart2 { get; set; }

    public string? WednesdayStart3 { get; set; }

    public virtual ICollection<AccVerifymodeRule> AccVerifymodeRules { get; set; } = new List<AccVerifymodeRule>();
}
