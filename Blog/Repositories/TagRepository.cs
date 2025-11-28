using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly SqlConnection _connection;

        public TagRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task<List<TagResponseDTO>> GetAllTagsAsync()
        {
            var sql = "SELECT * FROM Tag";

            return (await _connection.QueryAsync<TagResponseDTO>(sql)).ToList();

        }

        public async Task<Tag> GetTagByIdAsync(int id)
        {
            var sql = "SELECT * FROM Tag WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Tag>(sql, new { Id = id });
        }

        public async Task CreateTagAsync(Tag tag)
        {
            var sql = "INSERT INTO Tag (Name, Slug) VALUES (@Name, @Slug)";

            //Dapper ja faz a conexão sozinho
            //await _connection.OpenAsync();
            await _connection.ExecuteAsync(sql, new { tag.Name, tag.Slug });

        }

        public async Task UpdateTagAsync(Tag tag)
        {
            var sql = "UPDATE Tag SET Name = @Name, Slug = @Slug WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, tag);
        }

        public async Task DeleteTagAsync(int id)
        {
            var sql = "DELETE FROM Tag WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}

