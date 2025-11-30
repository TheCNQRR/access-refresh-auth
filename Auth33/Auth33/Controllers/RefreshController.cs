using Auth33.Dto;
using Auth33.Services;
using Microsoft.AspNetCore.Mvc;

namespace Auth33.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefreshController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    
    [HttpPost]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokensRequest request)
    {
        if (request.RefreshToken == null)
        {
            return Unauthorized(null);
        }
        
        var response = await _authService.RefreshTokens(request.RefreshToken);
    
        if (response == null)
        {
            return Unauthorized(null);
        }
    
        return Ok(response);
    }
}