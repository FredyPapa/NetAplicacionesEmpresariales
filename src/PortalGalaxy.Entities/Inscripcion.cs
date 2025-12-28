namespace PortalGalaxy.Entities;

public class Inscripcion : EntityBase
{
    public int AlumnoId { get; set; }
    public Alumno Alumno { get; set; } = null!;
    public int TallerId { get; set; }
    public Taller Taller { get; set; } = null!;
    public SituacionInscripcion Situacion { get; set; }
}