namespace PortalGalaxy.Entities;

public class Categoria : EntityBase
{
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
}