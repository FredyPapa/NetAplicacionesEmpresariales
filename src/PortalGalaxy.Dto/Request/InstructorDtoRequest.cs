namespace PortalGalaxy.Dto.Request;

public class InstructorDtoRequest
{
    public string Nombres { get; set; } = null!;
    public string NroDocumento { get; set; } = null!;
    public int CategoriaId { get; set; }

    public int? CategoriaSeleccionada { get; set; }
}