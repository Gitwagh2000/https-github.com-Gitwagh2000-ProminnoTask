using Microsoft.AspNetCore.Mvc;
using Prominno.Application.DTOs.Auth;
using Prominno.Application.Interfaces;

namespace Prominno.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin(LoginRequestDto request)
        {
            var response = await _authService.AdminLoginAsync(request);

            return Ok(response);
        }

        [HttpPost("seller-login")]
        public async Task<IActionResult> SellerLogin(LoginRequestDto request)
        {
            var response = await _authService.SellerLoginAsync(request);

            return Ok(response);
        }
    }
}
