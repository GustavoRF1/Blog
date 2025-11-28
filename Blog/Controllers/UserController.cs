using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private UserService _userService;

        public UserController(UserService service)
        {
            _userService = service;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("On the line");
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserByIdAsync(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            return Ok(user);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateUserAsync(UserRequestDTO user)
        {
            await _userService.CreateUserAsync(user);

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUserAsync(int id, UserUpdateDTO user)
        {
            await _userService.UpdateUserAsync(id, user);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUserAsync(int id)
        {
            await _userService.DeleteUserAsync(id);

            return NoContent();
        }

        [HttpGet("GetAllUserRoles")]
        public async Task<ActionResult> GetAllUserRolesAsync()
        {
            var users = await _userService.GetAllUserRolesAsync();

            return Ok(users);
        }

        [HttpGet("GetUserRoles/{id}")]
        public async Task<ActionResult> GetUserRolesById(int id)
        {
            try
            {
                var user = await _userService.GetUserRolesByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
