using Auth33.Dto;
using Auth33.Services;
using Microsoft.AspNetCore.Mvc;

namespace Auth33.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.Login(request);
        
        if (response == null)
        {
            return Unauthorized(null);
        }
        
        return Ok(response);
    }
}