using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories;
using Blog.API.Repositories.Interfaces;

namespace Blog.API.Services
{
    public class RoleService
    {
        private RoleRepository _roleRepository;

        public RoleService(RoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<List<RoleResponseDTO>> GetAllRolesAsync()
        {
            return await _roleRepository.GetAllRolesAsync();
        }

        public async Task<RoleResponseDTO> GetRoleByIdAsync(int id)
        {
            var role = await _roleRepository.GetRoleByIdAsync(id);

            if (role == null)
                return null;

            return new RoleResponseDTO
            {
                Id = role.Id,
                Name = role.Name,
                Slug = role.Slug
            };
        }

        public async Task CreateRoleAsync(RoleRequestDTO role)
        {
            var newRole = new Role(role.Name,
                                   role.Name.ToLower().Replace(" ", "-"));

            await _roleRepository.CreateRoleAsync(newRole);
        }

        public async Task<RoleResponseDTO> UpdateRoleAsync(int id, RoleRequestDTO request)
        {
            var role = await _roleRepository.GetRoleByIdAsync(id);

            role.Update(
                request.Name,
                request.Name.ToLower().Replace(" ", "-")
            );

            await _roleRepository.UpdateRoleAsync(role);

            return new RoleResponseDTO
            {
                Name = role.Name,
                Slug = role.Slug
            };
        }

        public async Task DeleteRoleAsync(int id)
        {
            await _roleRepository.DeleteRoleAsync(id);
        }
    }
}
