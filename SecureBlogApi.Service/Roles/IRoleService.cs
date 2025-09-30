

using SecureBlogApi.Domain;
using SecureBlogApi.Service.Roles.Dto;

namespace SecureBlogApi.Service.Roles
{
    public interface IRoleService
    {
      Task<Role> AddRole(CreateUpdateRoleDto input);       
        Task<Role> UpdateRole(int id, CreateUpdateRoleDto input);
        Task DeleteRole(int id);
        Task<List<RoleDto>> GetAllRoles();
    }
}
