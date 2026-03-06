using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;

namespace PortalGalaxy.WebApp.Proxy.Interfaces;

public interface IUserProxy
{
    Task<LoginDtoResponse> Login(LoginDtoRequest request);
    
    Task Register(RegisterUserDto request);
    
    Task ChangePassword(ChangePasswordDtoRequest request);
    
    Task SendTokenToResetPassword(GenerateTokenToResetDtoRequest request);
    Task ResetPassword(ResetPasswordDtoRequest request);
}