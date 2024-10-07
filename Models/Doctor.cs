using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public int? DepartmentId { get; set; }

    public int? ExperienceYears { get; set; }

    public string? Qualification { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<DoctorAvailability> DoctorAvailabilities { get; set; } = new List<DoctorAvailability>();

    public virtual User DoctorNavigation { get; set; } = null!;
}
