using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private TagService _tagService;

        public TagController(TagService service)
        {
            _tagService = service;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("On the line");
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<TagResponseDTO>>> GetAllTagsAsync()
        {
            var tags = await _tagService.GetAllTagsAsync();

            return Ok(tags);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tag>> GetTagByIdAsync(int id)
        {
            var tag = await _tagService.GetTagByIdAsync(id);

            return Ok(tag);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateTagAsync(TagRequestDTO tag)
        {
            await _tagService.CreateTagAsync(tag);

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTagAsync(int id, TagRequestDTO tag)
        {
            await _tagService.UpdateTagAsync(id, tag);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTagAsync(int id)
        {
            await _tagService.DeleteTagAsync(id);

            return NoContent();
        }
    }
}
