using Auth33.Dto;
using Auth33.Services;
using Microsoft.AspNetCore.Mvc;

namespace Auth33.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegisterController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var response = await _authService.Register(request);
        
        return StatusCode(201, response);
    }
}