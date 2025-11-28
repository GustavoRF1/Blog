using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;

namespace Blog.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnection _connection;

        public UserRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync()
        {
            var sql = "SELECT * FROM [User]";

            return (await _connection.QueryAsync<UserResponseDTO>(sql)).ToList();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            var sql = "SELECT * FROM [User] WHERE Id = @Id";

            return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task CreateUserAsync(User user)
        {
            var sql = "INSERT INTO [User] ([Name], Email, PasswordHash, Bio, [Image], Slug) VALUES (@Name, @Email, @PasswordHash, @Bio, @Image, @Slug)";

            await _connection.ExecuteAsync(sql, new { user.Name, user.Email, user.PasswordHash, user.Bio, user.Image, user.Slug });
        }

        public async Task UpdateUserAsync(User user)
        {
            var sql = "UPDATE [User] SET [Name] = @Name, Email = @Email, PasswordHash = @PasswordHash WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { user.Name, user.Email, user.PasswordHash, user.Id });
        }

        public async Task DeleteUserAsync(int id)
        {
            var sql = "DELETE FROM [User] WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<List<UserResponseDTO>> GetAllUserRolesAsync()
        {
            var sql = @"SELECT u.Id, u.Name, u.Email, u.PasswordHash, u.Bio, u.Image, u.Slug, r.Id, r.Name, r.Slug FROM[USER] u
                                                                                                            Join[UserRole] ur
                                                                                                             ON u.id = ur.UserId
                                                                                                            Join[Role] r
                                                                                                            ON r.Id = ur.RoleId";

            var usersDictionary = new Dictionary<int, UserResponseDTO>();

            await _connection.QueryAsync<UserResponseDTO, RoleResponseDTO, UserResponseDTO>(sql, (user, role) =>
            {
                if (!usersDictionary.TryGetValue(user.Id, out var existingUser))
                {
                    existingUser = user;
                    existingUser.Roles = new List<RoleResponseDTO>();
                    usersDictionary.Add(existingUser.Id, existingUser);
                }
                if (role != null)
                {
                    if (!existingUser.Roles.Any(r => r.Id == role.Id))
                    {
                        existingUser.Roles.Add(role);
                    }
                }
           
                return existingUser;

            },
            splitOn: "Id");
            return usersDictionary.Values.ToList();
        }

        public async Task<UserResponseDTO> GetUserRolesByIdAsync(int userId)
        {
            var sql = @" SELECT u.Id, u.Name, u.Email, u.PasswordHash, u.Bio, u.Image, u.Slug, r.Id, r.Name, r.Slug FROM [User] u
                                                                                                            LEFT JOIN [UserRole] ur 
                                                                                                            ON u.id = ur.UserId
                                                                                                            LEFT JOIN [Role] r 
                                                                                                            ON r.Id = ur.RoleId
                                                                                                            WHERE u.Id = @Id";

            var userDictionary = new Dictionary<int, UserResponseDTO>();

            await _connection.QueryAsync<UserResponseDTO, RoleResponseDTO, UserResponseDTO>(sql, (user, role) =>
            {
                if (!userDictionary.TryGetValue(user.Id, out var existingUser))
                {
                    existingUser = user;
                    existingUser.Roles = new List<RoleResponseDTO>();
                    userDictionary.Add(existingUser.Id, existingUser);
                }
                if (role != null)
                {
                    if (!existingUser.Roles.Any(r => r.Id == role.Id))
                    {
                        existingUser.Roles.Add(role);
                    }
                }
                    return existingUser;
                },
                new { Id = userId },
                splitOn : "Id");

            return userDictionary.Values.FirstOrDefault();
        }
    };
}

