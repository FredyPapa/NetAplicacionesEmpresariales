using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Repositories.Interfaces;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.ApiRest.Controller;

[Route("api/[controller]")]
[ApiController]
public class InscripcionesController : ControllerBase
{
    private readonly IInscripcionService _service;
    private readonly IAlumnoRepository _alumnoRepository;

    public InscripcionesController(IInscripcionService service, IAlumnoRepository alumnoRepository)
    {
        _service = service;
        _alumnoRepository = alumnoRepository;
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromQuery] BusquedaInscripcionRequest request)
    {
        var response = await _service.ListAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }
    
    [HttpGet("mis-inscripciones")]
    [Authorize]
    public async Task<IActionResult> ListAsync([FromQuery] BusquedaMisInscripcionesRequest request)
    {
        var email = User.Claims.First(p => p.Type == ClaimTypes.Email).Value;
        var alumno = await _alumnoRepository.FindByEmailAsync(email);
        if(alumno is null) return BadRequest("No se encontró el alumno");
        var response = await _service.ListAsync(alumno.Id,request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _service.FindByIdAsync(id);
        return Ok(response);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] InscripcionDtoRequest request)
    {
        var email = User.Claims.First(p => p.Type == ClaimTypes.Email).Value;
        var response = await _service.AddAsync(email, request);
        
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("masiva")]
    [Authorize]
    public async Task<IActionResult> PostMasiva([FromBody] InscripcionMasivaDtoRequest request)
    {
        var response = await _service.AddMasivaAsync(request);
        
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Put(int id, [FromBody] InscripcionDtoRequest request)
    {
        var email = User.Claims.First(p => p.Type == ClaimTypes.Email).Value;
        var response = await _service.UpdateAsync(email, id, request);
        
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.DeleteAsync(id);
        
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPatch("{id:int}/cambiar-situacion")]
    [Authorize]
    public async Task<IActionResult> CambiarSituacion(int id)
    {
        var response = await _service.CambiarSituacionAsync(id);
        
        return response.Success ? Ok(response) : BadRequest(response);
    }
}