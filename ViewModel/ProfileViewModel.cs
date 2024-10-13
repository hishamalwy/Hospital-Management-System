using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Hospital_Management_System.ViewModel
{
    public class ProfileViewModel
    {
        [Required]
        public string? FullName { get; set; }

        [EmailAddress]
        [ReadOnly(true)]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public string? MedicalHistory { get; set; }

        public string? Allergies { get; set; }

        public string? CurrentMedications { get; set; }

        public string? EmergencyContact { get; set; }

        public List<SelectListItem> GenderOptions { get; set; }
    }
}
