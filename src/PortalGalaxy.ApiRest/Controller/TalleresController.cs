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

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] TallerDtoRequest request)
    {
        var response = await _service.AddAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _service.FindByIdAsync(id);
        return Ok(response);
    }
    
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] TallerDtoRequest request)
    {
        var response = await _service.UpdateAsync(id, request);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.DeleteAsync(id);
        return Ok(response);
    }
}