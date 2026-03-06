using Microsoft.AspNetCore.Components;
using PortalGalaxy.Dto.Request;

namespace PortalGalaxy.WebApp.Pages.Auth;

public partial class Recover : ComponentBase
{
    public GenerateTokenToResetDtoRequest Request { get; set; } = new();
    public bool IsLoading { get; set; }

    private async Task OnValidReset()
    {
        try
        {
            IsLoading = true;
            await UserProxy.SendTokenToResetPassword(Request);
            ToastService.ShowSuccess("Si el correo es correcto, se enviarán las instrucciones para recuperar su cuenta");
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