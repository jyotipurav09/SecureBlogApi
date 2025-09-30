

using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Roles
{
    public interface IRoleRepository
    {
        Task<Role> CreateRole(Role role);
        Task<Role> GetById(int id);
        Task <List<Role>> GetAllRoles();
        Task DeleteRole(int id);
        Task<Role> UpdateRole(int id,Role role);

    }
}
