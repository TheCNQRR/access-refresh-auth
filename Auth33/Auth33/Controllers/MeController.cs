using System.Security.Claims;
using Auth33.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth33.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMe()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(null);
        }
        
        var user = await _authService.GetUser(userId);
        
        if (user == null)
            return Unauthorized(null);
        
        return Ok(user);
    }
}