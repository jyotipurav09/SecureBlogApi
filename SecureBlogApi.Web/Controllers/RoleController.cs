using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SecureBlogApi.Service.Roles;
using SecureBlogApi.Service.Roles.Dto;

namespace SecureBlogApi.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        [HttpGet]
        public async Task<List<RoleDto>> GetAllRoles()
        {
            return await _roleService.GetAllRoles();

        }

        [HttpPost]
        public async Task<ActionResult> CreateRole(CreateUpdateRoleDto role)
        {
            var Result = await _roleService.AddRole(role);
            return Ok(Result);

        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateRole(int id, CreateUpdateRoleDto input)
        {
            var Result = await _roleService.UpdateRole(id, input);
            return Ok(Result);
        }
        [HttpDelete("{id}")]

        public async Task<ActionResult> DeleteRole(int id)
         {
            await _roleService.DeleteRole(id);
            return Ok("Role Deleted Successfully");
        }
    }
}