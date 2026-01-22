using Microsoft.AspNetCore.Mvc;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.ApiRest.Controller;

[ApiController]
[Route("api/[controller]")]
public class TalleresController : ControllerBase
{
    private readonly ITallerService _service;

    public TalleresController(ITallerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarTalleres([FromQuery] BusquedaTallerRequest request)
    {
        var response = await _service.ListAsync(request);
        return Ok(response);
    }
}