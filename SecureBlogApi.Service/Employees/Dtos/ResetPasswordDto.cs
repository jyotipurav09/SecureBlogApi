

using System.ComponentModel.DataAnnotations;

namespace SecureBlogApi.Service.Employees.Dtos
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage= "Code is required")]
        public string Code { get; set; }
       
        
        [Required(ErrorMessage = " Password is required")]
        [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters long")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
      
    }
}
