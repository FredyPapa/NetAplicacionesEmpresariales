using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.ApiRest.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService service, ILogger<UsersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginDtoRequest request)
    {
        var response = await _service.LoginAsync(request);

        _logger.LogInformation("Se inicio sesion desde {RequestID}", HttpContext.Connection.Id);

        return response.Success ? Ok(response) : Unauthorized(response);
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto request)
    {
        var response = await _service.RegisterAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDtoRequest request)
    {
        var email = HttpContext.User.Claims.First(p => p.Type == ClaimTypes.Email).Value;
        var response = await _service.ChangePasswordAsync(email, request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    public async Task<IActionResult> SendTokenToResetPassword([FromBody] GenerateTokenToResetDtoRequest request)
    {
        var response = await _service.SendTokenToResetPasswordAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDtoRequest request)
    {
        var response = await _service.ResetPasswordAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}