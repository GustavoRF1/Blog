using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private PostService _postService;

        public PostController(PostService service)
        {
            _postService = service;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("On the line");
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<PostResponseDTO>>> GetAllPostsAsync()
        {
            var posts = await _postService.GetAllPostsAsync();

            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPostByIdAsync(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            return Ok(post);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreatePostAsync(PostResponseDTO post)
        {
            await _postService.CreatePostAsync(post);

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePostAsync(int id, PostUpdateDTO post)
        {
            await _postService.UpdadePostAsync(id, post);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePostAsync(int id)
        {
            await _postService.DeletePostAsync(id);

            return NoContent();
        }

        [HttpGet("GetAllPostTags")]
        public async Task<ActionResult> GetAllPostTagsAsync()
        {
            var posts = await _postService.GetAllPostTagsAsync();

            return Ok(posts);
        }

        [HttpGet("GetPostTags/{id}")]
        public async Task<ActionResult> GetByPostTagsById(int id)
        {
            try
            {
                var post = await _postService.GetPostTagsByIdAsync(id);

                if (post == null)
                {
                    return NotFound();
                }

                return Ok(post);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
