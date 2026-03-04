namespace PortalGalaxy.Dto.Request;

public class BusquedaMisInscripcionesRequest : RequestBase
{
    public string? Taller { get; set; }
    public int? Situacion { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
}