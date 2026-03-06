using System.ComponentModel.DataAnnotations;

namespace PortalGalaxy.Dto.Request;

public class ChangePasswordDtoRequest
{
    [Required(ErrorMessage = "La clave anterior es obligatoria")]
    public string ClaveAnterior { get; set; } = null!;
    
    [Required(ErrorMessage = "La nueva clave es obligatoria")]
    public string Clave { get; set; } = null!;
    
    [Compare(nameof(Clave), ErrorMessage = "Las claves no coinciden")]
    public string ConfirmarClave { get; set; } = null!;
}