using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories;
using Blog.API.Repositories.Interfaces;
using Microsoft.Identity.Client;

namespace Blog.API.Services
{
    public class UserService
    {
        private UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }

        public async Task<UserResponseDTO> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            return new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                Bio = user.Bio,
                Image = user.Image,
                Slug = user.Slug
            };      
        }

        public async Task CreateUserAsync(UserRequestDTO user)
        {
            var newUser = new User(user.Name,
                                   user.Email,
                                   user.PasswordHash,
                                   user.Bio,
                                   user.Image,
                                   user.Name.ToLower().Replace(" ", "-")
                        );

            await _userRepository.CreateUserAsync(newUser);
        }

        public async Task UpdateUserAsync(int id, UserUpdateDTO request)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            user.Update(
                request.Name,
                request.Email,
                request.PasswordHash
                );

            await _userRepository.UpdateUserAsync(user);

        }

        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteUserAsync(id);
        }

        public async Task<List<UserResponseDTO>> GetAllUserRolesAsync()
        {
            return await _userRepository.GetAllUserRolesAsync();
        }

        public async Task<UserResponseDTO> GetUserRolesByIdAsync(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("ID de usuário inválido.");
            }

            return await _userRepository.GetUserRolesByIdAsync(userId);
        }
    }
}
