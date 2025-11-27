using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using UserManagement.Interfaces;
using UserManagement.Requests;
using UserManagement.Responses;

namespace UserManagement.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly IStringLocalizer<SharedResources> _loc;

        public AuthController(IAuthService auth, IStringLocalizer<SharedResources> loc)
        {
            _auth = auth;
            _loc = loc;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto, CancellationToken ct)
        {
            try
            {
                var tokens = await _auth.LoginAsync(dto.UsernameOrEmail, dto.Password, ct);
                return Ok(new { message = _loc["LoginSuccess"], data = tokens });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = _loc["InvalidCredentials"] });
            }
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] TokenResponse dto, CancellationToken ct)
        {
            try
            {
                var tokens = await _auth.RefreshAsync(dto.RefreshToken, ct);
                return Ok(new { message = _loc["TokenRefreshed"], data = tokens });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = _loc["InvalidRefreshToken"] });
            }
        }
    }
}
