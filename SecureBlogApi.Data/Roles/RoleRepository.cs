

using Microsoft.EntityFrameworkCore;
using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ProjectContext _context;
        public RoleRepository(ProjectContext context)
        {
            _context = context;
        }

        public Task<Role> Create(Role role)
        {
            throw new NotImplementedException();
        }

        public async Task<Role> CreateRole(Role role)
        {
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

        }
        public async Task<List<Role>> GetAllRoles()
        {
            return await _context.Roles.ToListAsync();
        }
        public async Task<Role> GetById(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<Role> UpdateRole(int id, Role role)
        {
            var Role = await _context.Roles.FindAsync(id);
            if (Role == null)
            {
                throw new Exception("Role not found");
            }
            Role.Name = role.Name;
            Role.UpdatedDate = DateTime.Now;
            _context.Roles.Update(Role);
            await _context.SaveChangesAsync();
            return Role;
        }
    }
}
