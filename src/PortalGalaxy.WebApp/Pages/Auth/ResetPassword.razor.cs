using System.Text;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.WebApp.Proxy.Interfaces;

namespace PortalGalaxy.WebApp.Pages.Auth;

public partial class ResetPassword : ComponentBase
{
    private ResetPasswordDtoRequest Request { get; set; } = new();

    [Parameter]
    [SupplyParameterFromQuery(Name = "email")]
    public string? Email { get; set; }

    [Parameter]
    [SupplyParameterFromQuery(Name = "token")]
    public string? Token { get; set; }

    public bool IsLoading { get; set; }
    public bool Inhabilitar { get; set; }

    [Inject] public IUserProxy UserProxy { get; set; } = null!;
    [Inject] public IToastService ToastService { get; set; } = null!;
    [Inject] public NavigationManager NavigationManager { get; set; } = null!;

    protected override void OnParametersSet()
    {
        Console.WriteLine("email: {0}", Email);
        Console.WriteLine("token: {0}", Token);

        Request.Email = string.IsNullOrWhiteSpace(Email) ? string.Empty : Email.Trim();

        // decodificar el token
        if (!string.IsNullOrWhiteSpace(Token))
        {
            Request.Token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Token));
            Console.WriteLine("token: {0}", Request.Token);
        }
    }

    private async Task OnValidReset()
    {
        try
        {
            IsLoading = true;
            Inhabilitar = true;
            await UserProxy.ResetPassword(Request);
            ToastService.ShowSuccess("Se ha establecido una nueva contraseña para tu cuenta");
            NavigationManager.NavigateTo("login");
        }
        catch (Exception ex)
        {
            ToastService.ShowError(ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }
}