using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string? MedicalHistory { get; set; }

    public string? Allergies { get; set; }

    public string? CurrentMedications { get; set; }

    public string? EmergencyContact { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual User PatientNavigation { get; set; } = null!;
}
