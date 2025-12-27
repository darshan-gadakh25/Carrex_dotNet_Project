using CareerX_dotnet.Model.Enums;
using System.ComponentModel.DataAnnotations;
namespace CareerX_dotnet.Model;

public class Users
{
    [Key]
    public int UserId { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 8,
    ErrorMessage = "Password must be at least 8 characters long")]
    [RegularExpression(
    @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$",
    ErrorMessage = "Password must contain at least one letter, one number, and one special character"
)]
    public string Password { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; }
    
    [Range(1, 100, ErrorMessage = "Age must be between 18 and 100")]
    public int Age { get; set; }
    
    public UserRole Role { get; set; } = UserRole.Student;
    
    public string Location { get; set; }
}
    
 