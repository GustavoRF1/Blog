using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Blog.API.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly SqlConnection _connection;

        public PostRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task<List<PostResponseDTO>> GetAllPostsAsync()
        {
            var sql = "SELECT * FROM Post";

            return (await _connection.QueryAsync<PostResponseDTO>(sql)).ToList();
        }

        public async Task<Post> GetPostByIdAsync(int id)
        {
            var sql = "SELECT * FROM Post WHERE Id = @Id";

            return await _connection.QueryFirstOrDefaultAsync<Post>(sql, new {Id = id});
        }

        public async Task CreatePostAsync(Post post)
        {
            var sql = @"INSERT INTO Post(CategoryId, AuthorId, Title, Summary, Body, Slug, CreateDate, LastUpdateDate) 
                                 VALUES (@CategoryId, @AuthorId, @Title, @Summary, @Body, @Slug, @CreateDate, @LastUpdateDate)";

            await _connection.ExecuteAsync(sql, new { post.AuthorId, post.CategoryID, post.Title, post.Summary, post.Body, post.Slug, post.CreateDate, post.LastUpdateDate });
        }

        public async Task UpdatePostAsync(Post post)
        {
            var sql = @"UPDATE Post 
                        SET Title = @Title, Summary = @Summary, Body = @Body
                        WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { post.Title, post.Summary, post.Body, post.Id });
        }

        public async Task DeletePostAsync(int id)
        {
            var sql = "DELETE FROM Post WHERE Id = @Id";

            await _connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<List<PostResponseDTO>> GetAllPostTagsAsync()
        {
            var sql = @"SELECT (p.Id, p.CategoryId, p.AuthorId, p.Title, p.Summary, p.Body, p.Slug, p.CreateDate, p.LastUpdateDate, t.Id, t.Name, t.Slug) FROM Post p
                                                                                                                                                   JOIN PostTag pt
                                                                                                                                                   ON p.Id = pt.PostId
                                                                                                                                                   JOIN Tag t
                                                                                                                                                   ON t.Id = pt.TagId";

            var postDictionary = new Dictionary<int, PostResponseDTO>();

            await _connection.QueryAsync<PostResponseDTO, TagResponseDTO, PostResponseDTO>(sql, (post, tag) =>
            {
                if (!postDictionary.TryGetValue(post.Id, out var existingPost))
                {
                    existingPost = post;
                    existingPost.Tags = new List<TagResponseDTO>();
                    postDictionary.Add(existingPost.Id, existingPost);
                }
                if (post != null)
                {
                    if (!existingPost.Tags.Any(t => t.Id == tag.Id))
                    {
                        existingPost.Tags.Add(tag);
                    }
                }

                return existingPost;
            },
            splitOn: "Id");
            return postDictionary.Values.ToList();
        }

        public async Task<PostResponseDTO> GetPostTagsByIdAsync(int postId)
        {
            var sql = @"SELECT (p.Id, p.CategoryId, p.AuthorId, p.Title, p.Summary, p.Body, p.Slug, p.CreateDate, p.LastUpdateDate, t.Id, t.Name, t.Slug) FROM Post p
                                                                                                                                                   JOIN PostTag pt
                                                                                                                                                   ON p.Id = pt.PostId
                                                                                                                                                   JOIN Tag t
                                                                                                                                                   ON t.Id = pt.TagId
                                                                                                                                                   WHERE p.Id = @Id";

            var postDictionary = new Dictionary<int, PostResponseDTO>();

            await _connection.QueryAsync<PostResponseDTO, TagResponseDTO, PostResponseDTO>(sql, (post, tag) =>
            {
                if (!postDictionary.TryGetValue(post.Id, out var existingPost))
                {
                    existingPost = post;
                    existingPost.Tags = new List<TagResponseDTO>();
                    postDictionary.Add(existingPost.Id, existingPost);
                }
                if (tag != null)
                {
                    if (!existingPost.Tags.Any(t => t.Id == tag.Id))
                    {
                        existingPost.Tags.Add(tag);
                    }
                }
                return existingPost;
                },
            new { Id = postId },
            splitOn: "Id");

            return postDictionary.Values.FirstOrDefault();
        }
    };
}
