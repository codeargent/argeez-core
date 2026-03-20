using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Argeez.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize(AuthenticationSchemes = "Bearer")] // requires valid JWT
    public class ProtectedController : ControllerBase
    {
        // Any logged-in user
        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            return Ok(new { message = $"Welcome, {email}!" });
        }

        // Admins only
        [HttpGet("admin/users")]
        [Authorize(Roles = "admin")]
        public IActionResult AdminUsers()
        {
            return Ok(new { message = "Admin area" });
        }
    }
}
