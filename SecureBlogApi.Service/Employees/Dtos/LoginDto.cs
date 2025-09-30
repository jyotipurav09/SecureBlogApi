

using System.ComponentModel.DataAnnotations;

namespace SecureBlogApi.Service.Employees.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="UserName or Email is Required")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
