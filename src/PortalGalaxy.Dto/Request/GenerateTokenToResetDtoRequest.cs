using System.ComponentModel.DataAnnotations;

namespace PortalGalaxy.Dto.Request;

public class GenerateTokenToResetDtoRequest
{
    [EmailAddress]
    public string Email { get; set; } = null!;
}