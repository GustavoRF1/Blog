using Blog.API.Models;
using Blog.API.Models.DTOs;

namespace Blog.API.Repositories.Interfaces
{
    public interface IPostRepository
    {
        Task<List<PostResponseDTO>> GetAllPostsAsync();
        Task<Post> GetPostByIdAsync(int id);
        Task CreatePostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(int id);
        Task<List<PostResponseDTO>> GetAllPostTagsAsync();
        Task<PostResponseDTO> GetPostTagsByIdAsync(int postId);
    }
}
