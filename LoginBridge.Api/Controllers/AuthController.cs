using Google.Apis.Auth;
using LoginBridge.Api.Dtos;
using LoginBridge.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginBridge.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<long>> Register(RegisterDto userCreateDto)
        {
            try
            {
                var userId = await _authService.SignUpUserAsync(userCreateDto);
                return Ok(userId);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto userLoginDto)
        {
            try
            {
                var response = await _authService.LoginUserAsync(userLoginDto);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }

        [HttpPost("google/register")]
        public async Task<ActionResult<long>> GoogleRegister(GoogleAuthDto googleAuthDto)
        {
            try
            {
                var userId = await _authService.GoogleRegisterAsync(googleAuthDto);
                return Ok(userId);
            }
            catch (InvalidJwtException ex)
            {
                return BadRequest("Invalid Google ID token: " + ex.Message);
            }
        }

        [HttpPost("google/login")]
        public async Task<ActionResult<LoginResponseDto>> GoogleLogin(GoogleAuthDto googleAuthDto)
        {
            try
            {
                var response = await _authService.GoogleLoginAsync(googleAuthDto);
                return Ok(response);
            }
            catch (InvalidJwtException ex)
            {
                return BadRequest("Invalid Google ID token: " + ex.Message);
            }
        }
    }
}
