

using System.ComponentModel.DataAnnotations;

namespace SecureBlogApi.Service.Roles.Dto
{
    public class CreateUpdateRoleDto
    {
        [Required(ErrorMessage = "Name is Required!")]
        public string Name { get; set; }
    }
}
