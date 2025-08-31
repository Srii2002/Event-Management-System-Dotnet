using EventHive.API.DTOs;
using EventHive.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventHive.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;

        public AuthController(AuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var (success, error) = await _auth.RegisterAsync(dto);
            if (!success) return BadRequest(new { message = error });
            return Ok(new { message = "Registration successful" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var (success, token, error) = await _auth.LoginAsync(dto);
            if (!success) return Unauthorized(new { message = error });
            return Ok(new { token });
        }
    }
}
