using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class DoctorAvailability
{
    public int AvailabilityId { get; set; }

    public int? DoctorId { get; set; }

    public string? DayOfWeek { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public virtual Doctor? Doctor { get; set; }
}
