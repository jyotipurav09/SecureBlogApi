

using Microsoft.EntityFrameworkCore;
using SecureBlogApi.Data;
using SecureBlogApi.Data.Roles;
using SecureBlogApi.Domain;
using SecureBlogApi.Service.Roles.Dto;

namespace SecureBlogApi.Service.Roles
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository rolerepository)
        {
            _roleRepository = rolerepository;
        }

        public async Task<Role> AddRole(CreateUpdateRoleDto input)
        {
            var role = new Role
            {
                Name = input.Name,
                CreatedDate = DateTime.Now,
                
            };
            return await _roleRepository.CreateRole(role);
        }

        public async Task DeleteRole(int id)
        {
           await _roleRepository.DeleteRole(id);
        }

        public async Task<List<RoleDto>> GetAllRoles()
        {
            var roles = await _roleRepository.GetAllRoles();
            var mapData = roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                CreatedDate = DateTime.Now,

            }).ToList();
            return mapData;

        }

        public async Task<Role> UpdateRole(int id, CreateUpdateRoleDto input)
        {
            var role = new Role
            {
                Name = input.Name,
            
            };
            return await _roleRepository.UpdateRole(id, role);
        }
    }
}   

        