using System;
using System.Collections.Generic;

namespace WebApplicationZKBIO.Models;

public partial class AccVerifymodeRule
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

    public short? FridayTime1VsDoor { get; set; }

    public short? FridayTime1VsPerson { get; set; }

    public short? FridayTime2VsDoor { get; set; }

    public short? FridayTime2VsPerson { get; set; }

    public short? FridayTime3VsDoor { get; set; }

    public short? FridayTime3VsPerson { get; set; }

    public short? Holidaytype1Time1VsDoor { get; set; }

    public short? Holidaytype1Time1VsPerson { get; set; }

    public short? Holidaytype1Time2VsDoor { get; set; }

    public short? Holidaytype1Time2VsPerson { get; set; }

    public short? Holidaytype1Time3VsDoor { get; set; }

    public short? Holidaytype1Time3VsPerson { get; set; }

    public short? Holidaytype2Time1VsDoor { get; set; }

    public short? Holidaytype2Time1VsPerson { get; set; }

    public short? Holidaytype2Time2VsDoor { get; set; }

    public short? Holidaytype2Time2VsPerson { get; set; }

    public short? Holidaytype2Time3VsDoor { get; set; }

    public short? Holidaytype2Time3VsPerson { get; set; }

    public short? Holidaytype3Time1VsDoor { get; set; }

    public short? Holidaytype3Time1VsPerson { get; set; }

    public short? Holidaytype3Time2VsDoor { get; set; }

    public short? Holidaytype3Time2VsPerson { get; set; }

    public short? Holidaytype3Time3VsDoor { get; set; }

    public short? Holidaytype3Time3VsPerson { get; set; }

    public short? MondayTime1VsDoor { get; set; }

    public short? MondayTime1VsPerson { get; set; }

    public short? MondayTime2VsDoor { get; set; }

    public short? MondayTime2VsPerson { get; set; }

    public short? MondayTime3VsDoor { get; set; }

    public short? MondayTime3VsPerson { get; set; }

    public string Name { get; set; } = null!;

    public short? NewVerifyMode { get; set; }

    public short? SaturdayTime1VsDoor { get; set; }

    public short? SaturdayTime1VsPerson { get; set; }

    public short? SaturdayTime2VsDoor { get; set; }

    public short? SaturdayTime2VsPerson { get; set; }

    public short? SaturdayTime3VsDoor { get; set; }

    public short? SaturdayTime3VsPerson { get; set; }

    public short? SundayTime1VsDoor { get; set; }

    public short? SundayTime1VsPerson { get; set; }

    public short? SundayTime2VsDoor { get; set; }

    public short? SundayTime2VsPerson { get; set; }

    public short? SundayTime3VsDoor { get; set; }

    public short? SundayTime3VsPerson { get; set; }

    public short? ThursdayTime1VsDoor { get; set; }

    public short? ThursdayTime1VsPerson { get; set; }

    public short? ThursdayTime2VsDoor { get; set; }

    public short? ThursdayTime2VsPerson { get; set; }

    public short? ThursdayTime3VsDoor { get; set; }

    public short? ThursdayTime3VsPerson { get; set; }

    public short? TuesdayTime1VsDoor { get; set; }

    public short? TuesdayTime1VsPerson { get; set; }

    public short? TuesdayTime2VsDoor { get; set; }

    public short? TuesdayTime2VsPerson { get; set; }

    public short? TuesdayTime3VsDoor { get; set; }

    public short? TuesdayTime3VsPerson { get; set; }

    public short? WednesdayTime1VsDoor { get; set; }

    public short? WednesdayTime1VsPerson { get; set; }

    public short? WednesdayTime2VsDoor { get; set; }

    public short? WednesdayTime2VsPerson { get; set; }

    public short? WednesdayTime3VsDoor { get; set; }

    public short? WednesdayTime3VsPerson { get; set; }

    public string? TimesegId { get; set; }

    public virtual ICollection<AccDoorVerifymoderule> AccDoorVerifymoderules { get; set; } = new List<AccDoorVerifymoderule>();

    public virtual ICollection<AccPersonVerifymoderule> AccPersonVerifymoderules { get; set; } = new List<AccPersonVerifymoderule>();

    public virtual AccTimeseg? Timeseg { get; set; }
}
