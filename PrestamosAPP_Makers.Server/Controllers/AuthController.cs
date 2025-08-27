using Microsoft.AspNetCore.Mvc;
using PrestamosAPP_Makers.Application.DTOs;
using PrestamosAPP_Makers.Application.Services;

namespace PrestamosAPP_Makers.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistroUsuarioDto dto, CancellationToken ct)
        { await _auth.RegisterAsync(dto, ct); return Ok(); }

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginDto dto, CancellationToken ct)
            => Ok(await _auth.LoginAsync(dto, ct));
    }
}
