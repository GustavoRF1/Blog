using Blog.API.Models;
using Blog.API.Models.DTOs;
using Blog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private RoleService _roleService;

        public RoleController(RoleService service)
        {
            _roleService = service;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("On the line");
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<RoleResponseDTO>>> GetAllRolesAsync()
        {
            var roles = await _roleService.GetAllRolesAsync();

            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRoleByIdAsync(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);

            return Ok(role);
        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateRoleAsync(RoleRequestDTO role)
        {
            await _roleService.CreateRoleAsync(role);

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateRoleAsync(int id, RoleRequestDTO role)
        {
            await _roleService.UpdateRoleAsync(id, role);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRoleAsync(int id)
        {
            await _roleService.DeleteRoleAsync(id);

            return NoContent();
        }
    }
}
