using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PortalGalaxy.Common.Configuration;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.Services.Implementations;

public class FileUploader : IFileUploader
{
    private readonly ILogger<FileUploader> _logger;
    private readonly AppSettings _appConfig;

    public FileUploader(IOptions<AppSettings> options, ILogger<FileUploader> logger)
    {
        _logger = logger;
        _appConfig = options.Value;
    }
    public async Task<string> UploadFileAsync(string? base64Imagen, string? archivo)
    {
        if (string.IsNullOrWhiteSpace(base64Imagen) || string.IsNullOrWhiteSpace(archivo))
            return string.Empty;

        try
        {
            var client = new BlobServiceClient(_appConfig.StorageConfiguration.Path);
            var container = client.GetBlobContainerClient("portalgalaxy");

            var blob = container.GetBlobClient(archivo);
            
            await using var stream = new MemoryStream(Convert.FromBase64String(base64Imagen));
            await blob.UploadAsync(stream, overwrite: true);

            _logger.LogInformation("Se subio la imagen a Azure Blob Storage");

            return $"{_appConfig.StorageConfiguration.PublicUrl}/{archivo}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al subir archivos a Azure Blob Storage {Message}", ex.Message);
            return string.Empty;
        }
    }
}