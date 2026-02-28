using Microsoft.AspNetCore.Mvc;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Services.Interfaces;
using QuestPDF.Fluent;

namespace PortalGalaxy.ApiRest.Controller;

[ApiController]
[Route("api/[controller]")]
public class TalleresController : ControllerBase
{
    private readonly ITallerService _service;
    private readonly IPdfService _pdfService;

    public TalleresController(ITallerService service, IPdfService pdfService)
    {
        _service = service;
        _pdfService = pdfService;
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
    
    [HttpPost("pdf")]
    public async Task<IActionResult> GenerarPdf([FromBody] BusquedaTallerRequest request)
    {
        var response = await _pdfService.Generar(request);
        if (response is { Data: not null, Success: true })
        {
            var bytes = response.Data.GeneratePdf();
            
            return File(new MemoryStream(bytes), "application/pdf");
        }

        return Ok(response);
    }

    [HttpGet("simple")]
    public async Task<IActionResult> Get()
    {
        var response = await _service.ListSimpleAsync();
        
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("inscritos")]
    public async Task<IActionResult> GetInscritos([FromQuery] BusquedaInscritosPorTallerRequest request)
    {
        var response = await _service.ListAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}