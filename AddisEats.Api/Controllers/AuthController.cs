using AddisEats.Api.Common;
using AddisEats.Api.DTOs;
using AddisEats.Api.Services.AuthServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/v1/auth")]
[Tags("Authentication")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Register(RegisterRequest request)
    {
        var result = _authService.Register(request);

        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPost("login")]
    [EnableRateLimiting("Login")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Login(LoginRequest request)
    {
        var result = _authService.Login(request);

        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return Ok(result.Value);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Refresh(RefreshTokenRequest request)
    {
        var result = _authService.Refresh(request.RefreshToken);

        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return Ok(result.Value);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Logout(RefreshTokenRequest request)
    {
        var result = _authService.Logout(request.RefreshToken);

        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return NoContent();
    }
}