using System.Reflection.Metadata;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using Document = QuestPDF.Fluent.Document;

namespace PortalGalaxy.Services.Interfaces;

public interface IPdfService
{
    Task<BaseResponse<Document>> Generar(BusquedaTallerRequest request);
}