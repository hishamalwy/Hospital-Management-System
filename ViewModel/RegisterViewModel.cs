using System.ComponentModel.DataAnnotations;

namespace Hospital_Management_System.ViewModel;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Confirm password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "password not matchs.")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Role is required.")]
    [RegularExpression("Patient|Doctor", ErrorMessage = "Role must be either 'Patient' or 'Doctor'.")]
    public string Role { get; set; }
}
