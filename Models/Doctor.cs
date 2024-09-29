using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public string? Specialization { get; set; }

    public string? AvailableTimeSlots { get; set; }

    public int? YearsOfExperience { get; set; }

    public int? DepartmentId { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Department? Department { get; set; }

    public virtual User DoctorNavigation { get; set; } = null!;

    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
