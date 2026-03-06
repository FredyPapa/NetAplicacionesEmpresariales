using Microsoft.AspNetCore.Components;
using PortalGalaxy.Dto.Request;

namespace PortalGalaxy.WebApp.Pages.Auth;

public partial class PerfilUsuario : ComponentBase
{
    public ChangePasswordDtoRequest Request { get; set; } = new();
    public bool IsLoading { get; set; }

    private async Task ActualizarPerfil()
    {
        try
        {
            IsLoading = true;
            await UserProxy.ChangePassword(Request);
            ToastService.ShowSuccess("Contraseña actualizada con éxito");
            
            NavigationManager.NavigateTo("/login", forceLoad: true);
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