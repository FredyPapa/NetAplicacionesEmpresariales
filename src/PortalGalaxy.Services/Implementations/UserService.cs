using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PortalGalaxy.Common;
using PortalGalaxy.Common.Configuration;
using PortalGalaxy.DataAccess;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Entities;
using PortalGalaxy.Repositories.Interfaces;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.Services.Implementations;

public class UserService : IUserService
{
    private readonly UserManager<GalaxyIdentityUser> _userManager;
    private readonly IAlumnoRepository _alumnoRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<UserService> _logger;
    private readonly AppSettings _configuration;
    
    public UserService(IOptions<AppSettings> configuration,
        UserManager<GalaxyIdentityUser> userManager,
        IAlumnoRepository alumnoRepository,
        IEmailService emailService,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _alumnoRepository = alumnoRepository;
        _emailService = emailService;
        _logger = logger;
        _configuration = configuration.Value;
    }
    
    public async Task<LoginDtoResponse> LoginAsync(LoginDtoRequest request)
    {
        var response = new LoginDtoResponse();
        try
        {
            var identity = await _userManager.FindByNameAsync(request.Usuario);

            if (identity == null)
            {
                throw new SecurityException("Usuario no encontrado");
            }

            // Primero revisamos que el usuario no este bloqueado
            if (await _userManager.IsLockedOutAsync(identity))
            {
                throw new SecurityException("Usuario bloqueado por intentos fallidos");
            }

            // Validamos usuario y clave
            if (!await _userManager.CheckPasswordAsync(identity, request.Password))
            {
                response.ErrorMessage = "Clave incorrecta";
                _logger.LogWarning("Intento de acceso fallido para el usuario {usuario}", request.Usuario);
                await _userManager.AccessFailedAsync(identity);

                return response;
            }

            var roles = await _userManager.GetRolesAsync(identity);
            var fechaExpiracion = DateTime.Now.AddHours(1);

            // Vamos a devolver los Claims
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, identity.Id),
                new Claim(ClaimTypes.Name, identity.NombreCompleto),
                new Claim(ClaimTypes.Email, identity.Email!),
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            response.Roles = roles.ToList();

            // Generamos el JWT
            var llaveSimetrica = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.Jwt.SecretKey));
            var credenciales = new SigningCredentials(llaveSimetrica, SecurityAlgorithms.HmacSha256);

            var header = new JwtHeader(credenciales);

            var payload = new JwtPayload(_configuration.Jwt.Issuer,
                _configuration.Jwt.Audience,
                claims,
                DateTime.Now,
                fechaExpiracion);

            var token = new JwtSecurityToken(header, payload);

            response.Token = new JwtSecurityTokenHandler().WriteToken(token);
            response.NombreCompleto = identity.NombreCompleto;
            response.Success = true;

            _logger.LogInformation("Usuario {usuario} logueado correctamente", request.Usuario);

        }
        catch (SecurityException ex)
        {
            response.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Error al intentar loguear usuario {usuario}", request.Usuario);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al intentar loguear usuario {usuario}", request.Usuario);
            response.ErrorMessage = "Error desconocido";
        }
        
        return response;
    }

    public async Task<BaseResponse> RegisterAsync(RegisterUserDto request)
    {
        var response = new BaseResponse();

        try
        {
            var identity = new GalaxyIdentityUser
            {
                NombreCompleto = request.NombreCompleto,
                UserName = request.Usuario,
                Email = request.Email,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                PhoneNumber = request.Telefono
            };
            
            var result = await _userManager.CreateAsync(identity, request.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(identity, Constantes.RolAlumno);

                var alumno = new Alumno
                {
                    NombreCompleto = request.NombreCompleto,
                    Correo = request.Email,
                    Telefono = request.Telefono,
                    NroDocumento = request.NroDocumento,
                    Departamento = request.CodigoDepartamento,
                    Provincia = request.CodigoProvincia,
                    Distrito = request.CodigoDistrito,
                    FechaInscripcion = DateTime.Now
                };
                
                await _alumnoRepository.AddAsync(alumno);
                
                // Enviar un email
                await _emailService.SendEmailAsync(request.Email, "Bienvenido a Portal Galaxy", 
                    $@"<h1>Felicidades {alumno.NombreCompleto} - Portal Galaxy</h1>
                      <br />
                    <p style='font-weight: bold;'>¡Gracias por registrarte!</p>");
            }
            else
            {
                var sb = new StringBuilder();
                foreach (var error in result.Errors)
                {
                    sb.AppendLine(error.Description);
                }
                response.ErrorMessage = sb.ToString();
                sb.Clear();
            }
            
            response.Success = result.Succeeded;
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Error al registrar usuario";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }

        return response;
    }

    public async Task<BaseResponse> ChangePasswordAsync(string email, ChangePasswordDtoRequest request)
    {
        var response = new BaseResponse();

        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                response.ErrorMessage = "Usuario no encontrado";
                return response;
            }

            var result = await _userManager.ChangePasswordAsync(user, request.ClaveAnterior, request.Clave);
            if (!result.Succeeded)
            {
                var sb = new StringBuilder();
                foreach (var error in result.Errors)
                {
                    sb.AppendLine(error.Description);
                }
                response.ErrorMessage = sb.ToString();
                sb.Clear();
            }
            else
            {
                // Enviamos el correo electronico con la confirmación del cambio de clave
                await _emailService.SendEmailAsync(email, "Cambio de clave en Portal Galaxy", 
                    $@"<h1>Cambio de clave en Portal Galaxy</h1>
                      <br />
                    <p style='font-weight: bold;'>Tu clave ha sido cambiada correctamente.</p>");
            }
            
            response.Success = result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            response.ErrorMessage = "Error al cambiar la clave";
        }
        
        return response;
    }

    public async Task<BaseResponse> SendTokenToResetPasswordAsync(GenerateTokenToResetDtoRequest request)
    {
        var response = new BaseResponse();
        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                response.ErrorMessage = "El usuario no existe";
                return response;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            // codificamos el token
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            await _emailService.SendEmailAsync(user.Email!, "Portal Galaxy - Solicitud de reseteo de clave",
                @$"<h1>Solicitud de reseteo de clave en Portal Galaxy</h1>
                   <p>Por favor utilice el siguiente link para resetear su clave:</p>
                    <a href=""{_configuration.UrlFrontend}/reset-password?email={user.Email}&token={token}"" target=""_blank"">
                        Recuperar clave</a>
                    ");
            
            response.Success = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            response.ErrorMessage = "Error al solicitar la recuperacion de clave";
        }
        return response;
    }

    public async Task<BaseResponse> ResetPasswordAsync(ResetPasswordDtoRequest request)
    {
        var response = new BaseResponse();
        
        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                response.ErrorMessage = "El usuario no existe";
                return response;
            }
            
            var result = await _userManager.ResetPasswordAsync(user, request.Token, request.Clave);
            if (!result.Succeeded)
            {
                var sb = new StringBuilder();
                foreach (var error in result.Errors)
                {
                    sb.AppendLine(error.Description);
                }
                response.ErrorMessage = sb.ToString();
                sb.Clear();
                _logger.LogError("Error al establecer la clave para el usuario {usuario}", request.Email);
            }
            else
            {
                _logger.LogInformation("Clave establecida correctamente para el usuario {usuario}", request.Email);

                await _emailService.SendEmailAsync(request.Email, "Confirmación de clave reestablecida",
                    "Tu clave ha sido reestablecida correctamente.");
            }
            response.Success = result.Succeeded;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            response.ErrorMessage = "Error al resetear la clave";
        }
        
        return response;
    }
}