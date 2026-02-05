using BlazorBootstrap;
using CurrieTechnologies.Razor.SweetAlert2;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.WebApp.Proxy.Interfaces;

namespace PortalGalaxy.WebApp.Pages.Categorias;

public partial class CategoriasListPage
{
    public ICollection<CategoriaDtoResponse>? Lista { get; set; }
    public Grid<CategoriaDtoResponse> Grilla { get; set; } = null!;
    public bool IsLoading { get; set; }
    public string? Nombre { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public int TotalCount { get; set; }

    private async Task OnRefresh()
    {
        await Grilla.ResetPageNumber();
        await Grilla.RefreshDataAsync();
    }

    private void OnLimpiar()
    {
        Nombre = null;
    }

    private async Task OnSearch()
    {
        try
        {
            var response = await Proxy.ListAsync();
            
            if (!string.IsNullOrWhiteSpace(Nombre))
            {
                Lista = response.Where(x => x.Nombre.Contains(Nombre, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else
            {
                Lista = response;
            }
            
            TotalCount = Lista.Count;

            await OnRefresh();
        }
        catch (Exception ex)
        {
            ToastService.ShowError(ex.Message);
        }
    }

    private async Task<GridDataProviderResult<CategoriaDtoResponse>> OnReadData(
        GridDataProviderRequest<CategoriaDtoResponse> request)
    {
        CurrentPage = request.PageNumber;
        PageSize = request.PageSize;

        await OnSearch();

        IsLoading = false;

        return await Task.FromResult(new GridDataProviderResult<CategoriaDtoResponse>
        {
            Data = Lista ?? new List<CategoriaDtoResponse>(),
            TotalCount = TotalCount
        });
    }
    
    private void OnNuevo()
    {
        NavigationManager.NavigateTo("categoria/nuevo");
    }

    private void OnEditar(int id)
    {
        NavigationManager.NavigateTo($"/categoria/editar/{id}");
    }

    private async Task OnEliminar(int id)
    {
        var confirm = await Swal.FireAsync(new SweetAlertOptions("¿Desea eliminar?")
        {
            ShowCancelButton = true,
            CancelButtonText = "No",
            ConfirmButtonText = "Sí, eliminar",
            Icon = SweetAlertIcon.Warning,
            Text = "Esta acción no se puede deshacer"
        });

        if (confirm.IsConfirmed)
        {
            try
            {
                await Proxy.DeleteAsync(id);
                ToastService.ShowSuccess("Categoría eliminada correctamente");
                await OnRefresh();
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }
        }
    }
}