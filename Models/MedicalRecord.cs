using System;
using System.Collections.Generic;

namespace Hospital_Management_System.Models;

public partial class MedicalRecord
{
    public int RecordId { get; set; }

    public int? PatientId { get; set; }

    public int? DoctorId { get; set; }

    public DateTime RecordDate { get; set; }

    public string? Diagnosis { get; set; }

    public string? PrescribedMedications { get; set; }

    public string? Notes { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual Patient? Patient { get; set; }
}
