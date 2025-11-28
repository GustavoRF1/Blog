using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Repositories;

namespace Blog.API.Services
{
    public class PostService
    {
        private PostRepository _postRepository;

        public PostService(PostRepository postRepository) 
        { 
            _postRepository = postRepository;
        }

        public async Task<List<PostResponseDTO>> GetAllPostsAsync()
        {
            return await _postRepository.GetAllPostsAsync();
        }

        public async Task<PostResponseDTO> GetPostByIdAsync(int id)
        {
            var post = await _postRepository.GetPostByIdAsync(id);

            return new PostResponseDTO
            {
                Id = post.Id,
                CategoryID = post.CategoryID,
                AuthorId = post.AuthorId,
                Title = post.Title,
                Summary = post.Summary,
                Body = post.Body,
                Slug = post.Slug,
                CreateDate = post.CreateDate,
                LastUpdateDate = post.LastUpdateDate
            };
        }

        public async Task CreatePostAsync(PostResponseDTO post)
        {
            var newPost = new Post(post.CategoryID,
                                   post.AuthorId,
                                   post.Title,
                                   post.Summary,
                                   post.Body,
                                   post.Slug
                                   );

            await _postRepository.CreatePostAsync(newPost);
        }

        public async Task UpdadePostAsync(int id, PostUpdateDTO request)
        {
            var post = await _postRepository.GetPostByIdAsync(id);

            post.Update(request.Title, request.Summary, request.Body, request.Slug);

            await _postRepository.UpdatePostAsync(post);
        }

        public async Task DeletePostAsync(int id)
        {
            await _postRepository.DeletePostAsync(id);
        }

        public async Task<List<PostResponseDTO>> GetAllPostTagsAsync()
        {
            return await _postRepository.GetAllPostTagsAsync();
        }

        public async Task<PostResponseDTO> GetPostTagsByIdAsync(int postId)
        {
            if(postId <= 0)
            {
                throw new ArgumentException("ID de Post inválido");
            }

            return await _postRepository.GetPostTagsByIdAsync(postId);
        }
    }
}
