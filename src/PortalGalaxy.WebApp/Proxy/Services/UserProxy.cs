using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.WebApp.Proxy.Interfaces;

namespace PortalGalaxy.WebApp.Proxy.Services;

public class UserProxy : RestBase, IUserProxy
{
    public UserProxy(HttpClient httpClient) 
        : base("api/Users", httpClient)
    {
    }

    public async Task<LoginDtoResponse> Login(LoginDtoRequest request)
    {
        var response = await SendAsync<LoginDtoRequest, LoginDtoResponse>(request, HttpMethod.Post, "login");
        return response;
    }

    public async Task Register(RegisterUserDto request)
    {
        var response = await SendAsync<RegisterUserDto, BaseResponse>(request, HttpMethod.Post, "register");

        if (!response.Success)
            throw new ApplicationException(response.ErrorMessage);
    }

    public async Task ChangePassword(ChangePasswordDtoRequest request)
    {
        var response = await SendAsync<ChangePasswordDtoRequest, BaseResponse>(request, HttpMethod.Post, "changePassword");

        if (!response.Success)
            throw new ApplicationException(response.ErrorMessage);
    }

    public async Task SendTokenToResetPassword(GenerateTokenToResetDtoRequest request)
    {
        var response = await SendAsync<GenerateTokenToResetDtoRequest, BaseResponse>(request, HttpMethod.Post, "sendTokenToResetPassword");

        if (!response.Success)
            throw new ApplicationException(response.ErrorMessage);
    }

    public async Task ResetPassword(ResetPasswordDtoRequest request)
    {
        var response = await SendAsync<ResetPasswordDtoRequest, BaseResponse>(request, HttpMethod.Post, "resetPassword");

        if (!response.Success)
            throw new ApplicationException(response.ErrorMessage);
    }
}