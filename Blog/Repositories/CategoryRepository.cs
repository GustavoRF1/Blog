using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly SqlConnection _connection;

        public CategoryRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task<List<CategoryResponseDTO>> GetAllCategoriesAsync()
        {
            var sql = "SELECT * FROM Category";

            return (await _connection.QueryAsync<CategoryResponseDTO>(sql)).ToList();

        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            var sql = "SELECT * FROM Category WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task CreateCategoryAsync(Category category)
        {
            var sql = "INSERT INTO Category (Name, Slug) VALUES (@Name, @Slug)";

            //Dapper ja faz a conexão sozinho
            //await _connection.OpenAsync();
            await _connection.ExecuteAsync(sql, new { category.Name, category.Slug });

        }

        public async Task UpdateCategoryAsync(Category category)
        {
            var sql = "UPDATE Category SET Name = @Name, Slug = @Slug WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, category);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var sql = "DELETE FROM Category WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}

