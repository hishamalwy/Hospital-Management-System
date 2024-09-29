using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string? MedicalHistory { get; set; }

    public string? CurrentMedications { get; set; }

    public string? InsuranceDetails { get; set; }

    public string? EmergencyContact { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public virtual User PatientNavigation { get; set; } = null!;
}
