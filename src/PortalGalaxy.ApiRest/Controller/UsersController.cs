using Microsoft.AspNetCore.Mvc;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.ApiRest.Controller;

[ApiController]
[Route("api/[controller]/[action]")]
public class UsersController : ControllerBase
{
   private readonly IUserService _service;
   private readonly ILogger<UsersController> _logger;

   public UsersController(IUserService service,  ILogger<UsersController> logger)
   {
      _service = service;
      _logger = logger;
   }

   [HttpPost]
   public async Task<IActionResult> Login([FromBody] LoginDtoRequest request)
   {
      var response = await _service.LoginAsync(request);

      _logger.LogInformation("Se inició sesión desde {RequestID}", HttpContext.Connection.Id);
      
      return response.Success ? Ok(response) : Unauthorized(response);
   }

   [HttpPost]
   public async Task<IActionResult> Register([FromBody] RegisterUserDto request)
   {
      var response = await _service.RegisgterAsync(request);
      return response.Success ? Ok(response) : BadRequest(response);
   }
}