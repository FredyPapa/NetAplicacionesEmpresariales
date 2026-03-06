using System.ComponentModel.DataAnnotations;

namespace PortalGalaxy.Dto.Request;

public class ResetPasswordDtoRequest
{
    [Required(ErrorMessage = "El token es requerido")]
    public string Token { get; set; } = null!;
    
    [EmailAddress(ErrorMessage = "El correo electrónico es requerido")]
    public string Email { get; set; } = null!;
    
    [Required(ErrorMessage = "La clave es requerida")]
    public string Clave { get; set; } = null!;
    
    [Compare(nameof(Clave), ErrorMessage = "Las claves no coinciden")]
    public string ConfirmarClave { get; set; } = null!;
}