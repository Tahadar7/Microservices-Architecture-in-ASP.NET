using AuthService.DTO;
using AuthService.Entities;
using AuthService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService service, IConfiguration configuration) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDTO dTO)
        {
            var result = await service.RegisterUser(dTO);

            return StatusCode(result.Code, result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDTO dto)
        {
            var result = await service.LoginUser(dto);

            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpPatch("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserDTO dTO)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return StatusCode(StatusCodes.Status401Unauthorized, "Invalid Token Claims");
            }
            var result = await service.UpdateUser(int.Parse(userId), dTO);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpPatch("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO dTO)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return StatusCode(StatusCodes.Status401Unauthorized, "Invalid Token Claims");
            }
            var result = await service.ChangePassword(int.Parse(userId), dTO);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return StatusCode(StatusCodes.Status401Unauthorized, "Invalid Token Claims");
            }

            var result = await service.DeleteUser(int.Parse(userId));

            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return StatusCode(StatusCodes.Status401Unauthorized, "Invalid Token Claims");
            }

            var result = await service.GetCurrentUser(int.Parse(userId));

            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<IActionResult> AllUsers()
        {
            var result = await service.GetAllUsers();
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await service.GetUserByIdForAdmin(id);
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/delete/{id}")]
        public async Task<IActionResult> DeleteUserByAdmin(int id)
        {
            var result = await service.DeleteUserByAdmin(id);
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("users/assign-role/{id}")]
        public async Task<IActionResult> AssignRole(int id, [FromBody] AssignRoleDTO dto)
        {
            var result = await service.AssignRole(id, dto);
            return StatusCode(result.Code, result);
        }
    }
}
