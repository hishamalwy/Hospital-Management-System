using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class Schedule
{
    public int ScheduleId { get; set; }

    public int? StaffId { get; set; }

    public string? WorkDays { get; set; }

    public string? TimeSlots { get; set; }

    public string? ShiftType { get; set; }

    public virtual User? Staff { get; set; }
}
